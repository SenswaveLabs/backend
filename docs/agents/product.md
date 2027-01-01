# Product context

## What Senswave is

Senswave is a smart home platform for people who build their own devices. A typical device is a
microcontroller, such as a Raspberry Pi Pico, that talks MQTT. Senswave gives its owner a
mobile app to watch, control and automate it without writing an app.

Two groups of people use it, and both matter equally:

- **Owners** connect a broker, describe devices, build dashboards and automations, and share
  their home.
- **Household members** see live values and use the controls they are allowed to use.

## What people do with it

- Switch the mode or brightness of a self-built LED controller from a phone.
- Turn the lights off automatically when a room becomes empty.
- Keep receiving data and running automations when the app is closed.

## Main concepts

| Concept | Meaning |
|---------|---------|
| Data source | Where data comes from. Today this is an MQTT broker with topic subscriptions |
| Home | Groups rooms and devices, uses one data source, can be shared |
| Device | A physical device. Belongs to exactly one home and optionally to a room |
| Operation | One function of a device, such as power or temperature. Has a type and an MQTT topic, and stores its latest values |
| Data point | One MQTT topic of a data source that an operation reads and writes. Used by the operations of one device only |
| Widget | A control or readout on a dashboard, bound to one operation |
| Dashboard | A grid of widgets for one device |
| Tile | The short summary of a device on the home screen |
| Presence | Whether a device is available. When it is not, its controls are blocked |
| Automation | When the value of a trigger operation changes and all its conditions on operation values are met, it sends values to operations. Belongs to exactly one home and works only with the devices of that home |

Operation types: Text, Number, Boolean, Integer, Options, HexColor. The type and its
configuration decide which widgets, tiles and automation conditions fit.

## After a delete

A user can delete a home, a subscription, a broker, a device, an operation or a widget that is in use
([ADR 0020](../adr/0020-delete-dependents-first.md)).

- An operation can be without a data point. It keeps its history and widgets, but receives no data
  and cannot send.
- The presence and the conditions of automations keep using the last value of an unlinked operation. When
  the last presence value is false, the controls of the device stay blocked until the operation is linked
  again or the presence is changed.
- Deleting an operation also deletes its history, its widgets and their positions on dashboards. When the
  tile or the presence of the device used the operation, it goes back to default. Deleting a widget also
  removes it from every dashboard.
- Deleting a device also deletes its operations with their history, its widgets, dashboards and sharings.
  The topic subscriptions stay on the broker, and another device can use them.
- Deleting a home also deletes its rooms, sharings, invitations, devices with everything they own, and
  automations. The broker and its subscriptions stay, and another home can use the broker.
- An automation that used a deleted operation loses those triggers, conditions and results, is disabled
  and asks for a review. The review names the deleted operations. Enabling the automation clears it.
  An automation without a trigger or without a result cannot be enabled until the missing part is added.
- The owner can remove or replace the data source of a home with devices. The topic subscriptions of the
  broker are deleted, so the operations of the home are without a data point until somebody links them
  again. The broker stays.
- A home can be without a data source and keep its devices. See
  [Home without a data source](#home-without-a-data-source).

## Home without a data source

- Rooms, devices and dashboards can be created in a home without a data source.
- An operation or a data point needs one, because it uses a topic of the broker. Without it the API answers
  404 `BrokerNotFound`.
- Only the owner of the home can link a data source, also when the home already has devices.

## One home for each device and automation

- A device belongs to one home for its whole life. It cannot move to another home. To use it in
  another home, delete it and create it there.
- The same holds for an automation: it stays in its home until it is deleted.
- Triggers, conditions and results of an automation use only operations of devices in the home of
  the automation. This also holds for an owner of several homes: an automation cannot connect them.

## Who can do what

Access levels are ordered; each includes the ones before it:
`None` < `Display` < `Act` < `Manage` < `Owner`.

- The owner of a home owns all its devices.
- Automations of a home can be created, changed and deleted by its owner and by a person with
  `Manage` on the home. Each operation that is added must belong to a device of that home, and the
  person must be able to act on that device.
- A home is shared as `Display` or `Manage`. `Display` lets a person see the home and also act
  on its devices.
- A device can be shared separately as `Display`, `Action` or `Manage`. That setting replaces
  the access the person gets from the home.

## What to protect

- **Trust in controls.** Never report a command as successful when it was not sent.
- **Saved configuration.** Existing homes, devices and dashboards must keep working after an
  update.
- **The mobile app contract.** Users update the app later than we deploy the backend, so old
  app versions must keep working.
- **Privacy.** Homes, devices and their values belong to the people with access. Do not reveal
  even that a resource exists to anyone else.

## Related repositories

| Repository | What it is |
|------------|------------|
| [Mobile](https://github.com/SenswaveLabs/Mobile) | Public mobile app |
| [Release-Mobile](https://github.com/SenswaveLabs/Release-Mobile) | Private copy of the app used for releases. Its `PRODUCT.md` describes the app in detail |
| [Backend](https://github.com/SenswaveLabs/Backend) | Public backend |
| [Release-Backend](https://github.com/SenswaveLabs/Release-Backend) | This repository, used to release to our servers |
