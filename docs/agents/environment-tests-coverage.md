# Coverage of the environment tests

Which endpoint of the API has an [environment test](testing.md#environment-tests). An endpoint
counts as covered when a test calls it and asserts on the answer; a call inside another test
counts. Routes are written without the prefix `api/v{version}/`. Classes are in
`test/Presentation/Senswave.Presentation.Api.EndTests`.

The rule: a new endpoint gets a row in this table and an environment test in the same pull
request.

| Stage | Content | Issue |
|-------|---------|-------|
| 1 | Foundation, upgrade job, Users and Homes | [272](https://github.com/SenswaveLabs/backend/issues/272) |
| 2 | DataSources with MQTT | [279](https://github.com/SenswaveLabs/backend/issues/279) |
| 3 | Devices with MQTT | [280](https://github.com/SenswaveLabs/backend/issues/280) |
| 4 | Automations with MQTT | [281](https://github.com/SenswaveLabs/backend/issues/281) |

Other open issues: a workflow that runs the tests on staging and production
([282](https://github.com/SenswaveLabs/backend/issues/282)), and the decision about the v1
endpoints that have a v2 twin ([283](https://github.com/SenswaveLabs/backend/issues/283)). A v1
endpoint and its v2 twin have separate rows here.

`UpgradeTests` (`BeforeUpgrade_CreatesTheDataSet`, `AfterUpgrade_TheDataSetSurvived`) also calls
home, room, sharing, user settings, broker, subscription and home data source endpoints, starts
and stops the MQTT client of the upgrade broker, and creates, reads and deletes a device with two
operations on one topic, a Switch tile, a widget on a dashboard, a device sharing and an automation. The
first phase stores a value with a widget action. The second phase reads the displays of the device and the dashboard, lets the guest rename the device through
the device sharing, sends a widget action, and runs the automation with a message of a device. It also
reads the data point of each operation through v2, the details of a used and a free
data point, and the list of the data points of the home. The rows name the ordinary tests first.

In Homes, Automations and Devices a stranger gets 404 on every endpoint, the same as for a missing id.
A guest who lacks the right gets 403.

The live updates hub `signalr/liveupdates/live` is not an endpoint of this table;
`DeviceMessagingTests.DevicePublishes_ValueIsShownAndArrivesAsALiveUpdate` covers it.

| Method | Route | Version | Covering test | Stage |
|--------|-------|---------|---------------|-------|
| GET | /api/health (own port, when `SENSWAVE_HEALTH_URL` is set) | none | `EnvironmentHealthTests.Health_ReportsHealthy` | 1 |
| GET | api/version | none | `EnvironmentHealthTests.Version_ReturnsTheRunningVersion` | 1 |
| GET | .well-known/assetlinks.json | none | `EnvironmentHealthTests.WellKnownFiles_AreServed` | 1 |
| GET | .well-known/apple-app-site-association | none | `EnvironmentHealthTests.WellKnownFiles_AreServed` | 1 |
| POST | auth/login | 1 | `AuthTests.Login_ReturnsTokens` | 1 |
| POST | auth/refresh | 1 | `AuthTests.Refresh_ReturnsANewAccessToken` | 1 |
| POST | auth/login/google | 1 | needs a Google token, not covered | - |
| POST | auth/login/google | 2 | needs a Google token, not covered | - |
| POST | auth/register | 2 | `RegistrationTests.Register_Confirm_SignIn_DeleteAccount` (`Requires=Mailbox`) | 1 |
| GET | auth/confirmEmail | 2 | `RegistrationTests.Register_Confirm_SignIn_DeleteAccount` (`Requires=Mailbox`) | 1 |
| POST | users/consents | 1 | checked only as a success inside the sign-in of the fixture (`ApiSession`) and in `RegistrationTests.Register_Confirm_SignIn_DeleteAccount` (`Requires=Mailbox`) | 1 |
| GET | users | 1 | `UserTests.GetUser_ReturnsTheSignedInAccount` | 1 |
| PATCH | users/settings | 1 | `UserTests.UpdateSettings_ChangesAndRestoresASetting` | 1 |
| DELETE | users/account | 1 | `RegistrationTests.Register_Confirm_SignIn_DeleteAccount` (`Requires=Mailbox`) | 1 |
| GET | legal/terms | 1 | `LegalTests.Terms_HaveContent` | 1 |
| GET | legal/privacy | 1 | `LegalTests.PrivacyPolicy_HasContent` | 1 |
| POST | homes | 1 | `HomeTests.Home_Lifecycle` | 1 |
| GET | homes | 1 | `HomeTests.Home_Lifecycle` | 1 |
| GET | homes | 2 | `HomeTests.Home_Lifecycle` | 1 |
| GET | homes/{homeId} | 1 | `HomeTests.Home_Lifecycle`, `HomeAccessTests` | 1 |
| GET | homes/{homeId} | 2 | `HomeDataSourceTests.HomeDataSource_SetAndRemove` | 2 |
| PATCH | homes/{homeId} | 1 | `HomeTests.Home_Lifecycle`, `HomeAccessTests` | 1 |
| DELETE | homes/{homeId} | 1 | `HomeTests.Home_Lifecycle`, `HomeTests.Home_DeleteWithADeviceAndAnAutomation` | 1 |
| GET | homes/current | 1 | `HomeTests.Home_Lifecycle` | 1 |
| GET | homes/icons | 1 | `HomeTests.HomeIcons_AreListed` | 1 |
| PUT | homes/{homeId}/datasource | 1 | `HomeDataSourceTests.HomeDataSource_SetAndRemove` | 2 |
| DELETE | homes/{homeId}/datasource | 1 | `HomeDataSourceTests.HomeDataSource_SetAndRemove`, `HomeDataSourceTests.HomeDataSource_RemoveWhileDevicesUseIt` | 2 |
| GET | homes/{homeId}/datasources | 1 | `HomeDataSourceTests.HomeDataSource_SetAndRemove` | 2 |
| POST | homes/{homeId}/rooms | 1 | `RoomTests.Room_Lifecycle`, `HomeAccessTests` | 1 |
| GET | homes/{homeId}/rooms/{roomId} | 1 | `RoomTests.Room_Lifecycle` | 1 |
| GET | homes/{homeId}/rooms/display | 1 | `RoomTests.Room_Lifecycle`, `HomeAccessTests` | 1 |
| PATCH | homes/{homeId}/rooms/{roomId} | 1 | `RoomTests.Room_Lifecycle` | 1 |
| DELETE | homes/{homeId}/rooms/{roomId} | 1 | `RoomTests.Room_Lifecycle` | 1 |
| POST | homes/sharings | 1 | `HomeSharingTests` (through `ShareHome`) | 1 |
| PUT | homes/sharings | 1 | `HomeSharingTests` (through `ShareHome`) | 1 |
| GET | homes/sharings | 1 | `HomeSharingTests`.Sharing_InviteAcceptListLeave | 1 |
| DELETE | homes/sharings/leave/{homeId} | 1 | `HomeSharingTests`.Sharing_InviteAcceptListLeave | 1 |
| DELETE | homes/sharings/{homeSharingId} | 1 | `HomeSharingTests`.Sharing_OwnerDeletesIt | 1 |
| POST | datasources/brokers | 1 | `BrokerTests.Broker_Lifecycle` (through `CreateBroker`) | 2 |
| POST | datasources/brokers/{brokerId}/subscriptions | 1 | `SubscriptionTests.Subscription_Lifecycle`, `BrokerAccessTests.Intruder_CannotReachTheBroker` | 2 |
| DELETE | datasources/brokers/{brokerId} | 1 | `BrokerTests.Broker_Lifecycle`, `BrokerTests.Broker_DeleteWhileInUse` (a running client, a home and an operation), `BrokerAccessTests.Intruder_CannotReachTheBroker` | 2 |
| DELETE | datasources/brokers/{brokerId}/subscriptions/{subscriptionId} | 1 | `SubscriptionTests.Subscription_Lifecycle`, `SubscriptionTests.Subscription_DeleteWhileAnOperationUsesIt` | 2 |
| GET | datasources/brokers/{brokerId} | 1 | `BrokerTests.Broker_Lifecycle`, `BrokerAccessTests` | 2 |
| GET | datasources/brokers | 2 | `BrokerTests.Broker_Lifecycle` | 2 |
| GET | datasources/brokers | 1 | `BrokerTests.Broker_Lifecycle` | 2 |
| GET | datasources/brokers/{brokerId}/subscriptions | 2 | `SubscriptionTests.Subscription_Lifecycle`, `BrokerAccessTests.Intruder_CannotReachTheBroker` (an empty list for a foreign broker) | 2 |
| GET | datasources/brokers/{brokerId}/subscriptions | 1 | `SubscriptionTests.Subscription_Lifecycle`, `BrokerAccessTests.Intruder_CannotReachTheBroker` (404 for a foreign broker) | 2 |
| PATCH | datasources/brokers/{brokerId} | 1 | `BrokerTests.Broker_Lifecycle`, `BrokerAccessTests.Intruder_CannotReachTheBroker` | 2 |
| GET | datasources/brokers/{brokerId}/clients | 1 | `ClientTests.Client_StartStateRestartStopAndSessions`, `ClientTests.Client_RestartAfterLostConnection` | 2 |
| PATCH | datasources/brokers/{brokerId}/clients/restart | 1 | `ClientTests.Client_RestartAfterLostConnection` (204, after the MQTT session was taken over), `ClientTests.Client_StartStateRestartStopAndSessions` (400 for a connected client) | 2 |
| POST | datasources/brokers/{brokerId}/clients | 1 | `ClientTests.Client_StartStateRestartStopAndSessions`, `ClientTests.Client_ReceivesAMessageFromTheBroker` | 2 |
| DELETE | datasources/brokers/{brokerId}/clients | 1 | `ClientTests.Client_StartStateRestartStopAndSessions` (204, and 400 for a client that is not running) | 2 |
| GET | datasources/brokers/{brokerId}/sessions/{sessionId} | 1 | `ClientTests.Client_StartStateRestartStopAndSessions`, `ClientTests.Client_ReceivesAMessageFromTheBroker` | 2 |
| GET | datasources/brokers/{brokerId}/sessions | 2 | `ClientTests.Client_StartStateRestartStopAndSessions` (also an empty list), `BrokerAccessTests.Intruder_CannotReachTheBroker` (404 for a foreign broker) | 2 |
| GET | datasources/brokers/{brokerId}/sessions | 1 | `ClientTests.Client_StartStateRestartStopAndSessions` | 2 |
| POST | devices/dashboards | 1 | `DashboardTests.Dashboard_Lifecycle` (through `CreateDashboard`) | 3 |
| DELETE | devices/dashboards/{dashboardId}/widgets/{widgetId} | 1 | `DashboardTests.Dashboard_Lifecycle` | 3 |
| DELETE | devices/dashboards/{dashboardId} | 1 | `DashboardTests.Dashboard_Lifecycle`, `DeviceAccessTests.Intruder_CannotReachTheDevice` (404 for a stranger) | 3 |
| GET | devices/dashboards/{dashboardId}/display | 1 | `DashboardTests.Dashboard_Lifecycle` | 3 |
| GET | devices/dashboards/display | 2 | `DashboardTests.Dashboard_Lifecycle` | 3 |
| GET | devices/dashboards/display | 1 | `DashboardTests.Dashboard_Lifecycle` | 3 |
| GET | devices/dashboards/{dashboardId} | 1 | `DashboardTests.Dashboard_Lifecycle`, `DeviceAccessTests.Intruder_CannotReachTheDevice` | 3 |
| PUT | devices/dashboards/{dashboardId}/widgets | 1 | `DashboardTests.Dashboard_Lifecycle` | 3 |
| PATCH | devices/dashboards/{dashboardId} | 1 | `DashboardTests.Dashboard_Lifecycle`, `DeviceAccessTests.Intruder_CannotReachTheDevice` | 3 |
| POST | devices | 1 | `DeviceTests.Device_Lifecycle` (through `CreateDevice`), `DeviceTests.Device_InHomeWithoutDataSource` | 3 |
| DELETE | devices/{deviceId} | 1 | `DeviceTests.Device_Lifecycle`, `DeviceTests.Device_DeleteWithItsContent`, `DeviceAccessTests.Intruder_CannotReachTheDevice` | 3 |
| POST | devices/{deviceId}/tile/action | 1 | `DeviceMessagingTests.TileAndWidgetActions_ReachTheDevice` | 3 |
| GET | devices/{deviceId}/display | 1 | `DeviceTests.Device_Lifecycle`, `DeviceMessagingTests.DevicePublishes_ValueIsShownAndArrivesAsALiveUpdate` | 3 |
| GET | devices/display | 2 | `DeviceTests.Device_Lifecycle` | 3 |
| GET | devices/display | 1 | `DeviceTests.Device_Lifecycle` | 3 |
| GET | devices/icons | 1 | `DeviceTests.DeviceIcons_AreListed` | 3 |
| GET | devices/{deviceId} | 2 | `DeviceTests.Device_Lifecycle` | 3 |
| GET | devices/{deviceId} | 1 | `DeviceTests.Device_Lifecycle`, `DeviceAccessTests` | 3 |
| GET | devices | 1 | `DeviceTests.Device_Lifecycle` | 3 |
| PATCH | devices/{deviceId} | 1 | `DeviceTests.Device_Lifecycle`, `DeviceAccessTests`, `DeviceMessagingTests` (the tile, through `SetSwitchTile`) | 3 |
| POST | devices/datapoints | 1 | `DataPointTests.DataPoint_Lifecycle`, `DeviceAccessTests.Intruder_CannotReachTheDevice` (404 for a stranger) | 3 |
| GET | devices/datapoints | 1 | `DataPointTests.DataPoint_Lifecycle` (a free and a used data point), `DeviceAccessTests.Intruder_CannotReachTheDevice` (404 for a stranger), `UpgradeTests.AfterUpgrade_TheDataSetSurvived` | 3 |
| GET | devices/datapoints/{dataPointId} | 1 | `DataPointTests.DataPoint_Lifecycle` (a free and a used data point), `DeviceAccessTests.Intruder_CannotReachTheDevice` (404 for a stranger), `UpgradeTests.AfterUpgrade_TheDataSetSurvived` | 3 |
| POST | devices/operations | 1 | `OperationTests.Operation_LifecycleAndTypes`, `DeviceTests.Device_InHomeWithoutDataSource` (404 without a data source) | 3 |
| DELETE | devices/operations/{operationId} | 1 | `OperationTests.Operation_LifecycleAndTypes`, `OperationTests.Operation_DeleteWithAWidgetAndATile`, `AutomationTests.DeletingAnOperation_AsksForAReview`, `DeviceAccessTests.Intruder_CannotReachTheDevice` | 3 |
| GET | devices/operations/display | 1 | `OperationTests.Operation_LifecycleAndTypes` | 3 |
| GET | devices/operations/{operationId} | 2 | `OperationTests.Operation_LifecycleAndTypes` (`dataPointId` and no topic), `UpgradeTests.AfterUpgrade_TheDataSetSurvived` | 3 |
| GET | devices/operations/{operationId} | 1 | `OperationTests.Operation_LifecycleAndTypes` | 3 |
| PATCH | devices/operations/{operationId} | 1 | `OperationTests.Operation_LifecycleAndTypes` (the name and the data point), `DeviceAccessTests.Intruder_CannotReachTheDevice` | 3 |
| DELETE | devices/sharings/{deviceSharingId} | 1 | `DeviceSharingTests.DeviceSharing_SetListDelete` | 3 |
| GET | devices/sharings | 1 | `DeviceSharingTests.DeviceSharing_SetListDelete` | 3 |
| PUT | devices/sharings | 1 | `DeviceSharingTests.DeviceSharing_SetListDelete` (through `ShareDevice`), `DeviceAccessTests.Guest_HasTheAccessOfTheDeviceSharing` | 3 |
| POST | devices/widgets/{widgetId}/action | 1 | `DeviceMessagingTests.TileAndWidgetActions_ReachTheDevice`, `WidgetTests.Widget_LifecycleStateAndTypes` (400 for a disabled widget), `SubscriptionTests.Subscription_DeleteWhileAnOperationUsesIt` (409 for an unlinked operation), `DeviceAccessTests` | 3 |
| POST | devices/widgets | 1 | `WidgetTests.Widget_LifecycleStateAndTypes` (through `CreateWidget`) | 3 |
| DELETE | devices/widgets/{widgetId} | 1 | `WidgetTests.Widget_LifecycleStateAndTypes`, `DeviceAccessTests.Intruder_CannotReachTheDevice` (404 for a stranger) | 3 |
| GET | devices/widgets/display | 2 | `WidgetTests.Widget_LifecycleStateAndTypes` | 3 |
| GET | devices/widgets/display | 1 | `WidgetTests.Widget_LifecycleStateAndTypes` | 3 |
| GET | devices/widgets/types | 1 | `WidgetTests.Widget_LifecycleStateAndTypes` | 3 |
| GET | devices/widgets/{widgetId} | 1 | `WidgetTests.Widget_LifecycleStateAndTypes`, `DeviceAccessTests.Intruder_CannotReachTheDevice` | 3 |
| GET | devices/widgets/{widgetId}/values | 1 | `WidgetTests.Widget_LifecycleStateAndTypes` | 3 |
| PUT | devices/widgets/{widgetId}/state | 1 | `WidgetTests.Widget_LifecycleStateAndTypes` | 3 |
| PATCH | devices/widgets/{widgetId} | 1 | `WidgetTests.Widget_LifecycleStateAndTypes`, `DeviceAccessTests.Intruder_CannotReachTheDevice` | 3 |
| PUT | automations/{automationId}/state | 1 | `AutomationTests.OwnerManagesAnAutomation`, `AutomationTests.DeletingAnOperation_AsksForAReview` (clears the review), `AutomationAccessTests.AccessFollowsTheHomeSharing`, `AutomationMessagingTests` (through `SetAutomationState`) | 4 |
| POST | automations | 1 | `AutomationTests.OwnerManagesAnAutomation`, `AutomationMessagingTests` (through `CreateAutomation`), `UpgradeTests.BeforeUpgrade_CreatesTheDataSet` (through `CreateUpgradeResource`) | 4 |
| DELETE | automations/{automationId} | 1 | `AutomationTests.OwnerManagesAnAutomation`, `AutomationAccessTests.AccessFollowsTheHomeSharing` (404 for a stranger), `UpgradeTests.AfterUpgrade_TheDataSetSurvived` | 4 |
| DELETE | automations/conditions/{conditionId} | 1 | `AutomationTests.OwnerAddsAndRemovesTriggersConditionsAndResults` | 4 |
| DELETE | automations/results/{resultId} | 1 | `AutomationTests.OwnerAddsAndRemovesTriggersConditionsAndResults` | 4 |
| GET | automations/display | 1 | `AutomationTests.OwnerManagesAnAutomation`, `AutomationAccessTests.AccessFollowsTheHomeSharing` (404 for a stranger), `AutomationMessagingTests`, `UpgradeTests.AfterUpgrade_TheDataSetSurvived` | 4 |
| GET | automations/{automationId} | 1 | `AutomationTests.OwnerManagesAnAutomation`, `AutomationTests.DeletingAnOperation_AsksForAReview` (the review), `AutomationAccessTests.AccessFollowsTheHomeSharing` (404 for a stranger), `AutomationMessagingTests`, `UpgradeTests.AfterUpgrade_TheDataSetSurvived` | 4 |
| PUT | automations/conditions/{automationId} | 1 | `AutomationTests.OwnerAddsAndRemovesTriggersConditionsAndResults` | 4 |
| PUT | automations/results/{automationId} | 1 | `AutomationTests.OwnerAddsAndRemovesTriggersConditionsAndResults` | 4 |
| DELETE | automations/triggers/{triggerId} | 1 | `AutomationTests.OwnerAddsAndRemovesTriggersConditionsAndResults` | 4 |
| PUT | automations/triggers/{automationId} | 1 | `AutomationTests.OwnerAddsAndRemovesTriggersConditionsAndResults` | 4 |
| PATCH | automations/{automationId} | 1 | `AutomationTests.OwnerManagesAnAutomation`, `AutomationAccessTests.AccessFollowsTheHomeSharing` | 4 |

Not in this table: the other endpoints of `MapIdentityApi` (password reset, two-factor,
`manage/info`). They are decided when the Users coverage is completed.
