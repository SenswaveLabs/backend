# Home tile controls and readings

The existing v1 device endpoints support `Slider` and `Options` in addition to
Default, Switch and Display. Existing enum values, DTO fields and access checks
are unchanged. Both controls reuse `operationId` (stored as SwitchOperationId);
no database migration is required.

PATCH `/api/v1/devices/{deviceId}`:

```json
{"type":"Slider","operationId":"<numeric-operation-id>","configuration":{"step":1,"unit":"%"}}
```

Slider accepts Number or Integer operations. Its range comes from the operation,
must be finite and ordered, and must support the configured step. Step defaults
to 1; 0 permits a continuous Number slider. Integer steps must be positive and
integral. Discrete sliders support at most 10,000 steps because the installed
mobile native control allocates one entry per step. Unit length is at most 5.
Persist only step/unit; display responses also include `configuration.range`.

```json
{"type":"Options","operationId":"<options-operation-id>"}
```

Options uses the operation's unique option names, exposed as
`configuration.options: string[]` by device display endpoints. Tile configuration
is empty; payload mappings remain in the operation. A missing current reading
remains null. Both controls expose the latest operation value by timestamp.

POST `/api/v1/devices/{deviceId}/tile/action` accepts `{ "value": 50 }` or
`{ "value": "Auto" }`. Slider rejects wrong types, non-finite/out-of-range values
and values outside its step (the maximum remains reachable). Options accepts
only an exact allowed name, never the raw MQTT mapped value. Existing action
service handles compliance, presence, publication, value persistence and live updates.

Assignment keeps operation lookup within the target device. Wrong operation type
returns validation failure; an operation belonging to another device returns
not found. Invalid tile configuration is rejected before persistence. Switching
to Default clears action/display references as before.

Coverage: `ControlTileTests` in Devices.UnitTests and Devices.EndTests covers
mapping, ranges/steps, zero/null/latest values, valid/invalid actions, assignment,
display configuration, operation ownership, failed-assignment atomicity and reset.

## Display readings

Display retains the existing `displayableOperationId`, scalar `tile.value` and
`configuration.unit`. Optional integer `configuration.precision` is preserved
through assignment and display responses, including zero; it does not convert
or round stored operation values. Number, Integer and Boolean operations are supported.
Boolean Display is read only; all Display tile actions remain rejected.

PATCH `/api/v1/devices/{deviceId}`:

```json
{
  "type": "Display",
  "displayableOperationId": "<primary-operation-id>",
  "configuration": {
    "label": "Temperature",
    "unit": "°C",
    "readings": [
      { "operationId": "<humidity-operation-id>", "label": "Humidity", "unit": "%" }
    ]
  }
}
```

`label` is optional and limited to 64 characters. `readings` is optional and
contains at most eight additional readings. Each reading requires an operation
from the same device, with type Number, Integer or Boolean. References must be
unique and exclude the primary operation. Reading labels are optional and
limited to 64 characters; primary and additional units are limited to five.
Malformed configuration and invalid reading references return HTTP 400 before
persistence. Missing units default to an empty string.

V1 single-device and list display endpoints, and the V2 display list, decorate
the configuration with the primary `operationType` and each reading's latest
native `value` and `operationType`. Missing values remain null, numeric zero and
Boolean false are preserved, and labels default to operation names. Units are
display labels; values are never converted. Runtime `value` and `operationType`
fields submitted by a client are removed from persisted configuration.

Additional values load in one batch per device query, restricted to configured
operation IDs and their owning devices, with only the latest value per operation.
Updates to either primary or additional operations publish the existing tile
refresh event. Deleting a referenced operation returns the existing tile conflict
(HTTP 409); unassign it first. This also prevents deleting a primary Display
operation from cascading deletion of its tile.

`DisplayReadingsTests` in Devices.UnitTests and Devices.EndTests covers validation,
normalization, Boolean read-only behavior, native values, V1/V2 display responses,
live refresh selection and deletion conflicts. Existing Display validation and
assignment coverage now accepts Boolean operations. Verify changes with
`dotnet build Senswave.sln` and all three Devices test projects. End tests use
isolated PostgreSQL, RabbitMQ and MQTT test fixtures; handler tests do not prove
delivery to physical devices.
