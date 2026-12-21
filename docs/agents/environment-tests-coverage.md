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
([282](https://github.com/SenswaveLabs/backend/issues/282)), and the decision about the eight v1
endpoints that have a v2 twin ([283](https://github.com/SenswaveLabs/backend/issues/283)). A v1
endpoint and its v2 twin have separate rows here.

`UpgradeTests` (`BeforeUpgrade_CreatesTheDataSet`, `AfterUpgrade_TheDataSetSurvived`) also calls
home, room, sharing and user settings endpoints; the rows name the ordinary tests only.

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
| PATCH | homes/{homeId} | 1 | `HomeTests.Home_Lifecycle`, `HomeAccessTests` | 1 |
| DELETE | homes/{homeId} | 1 | `HomeTests.Home_Lifecycle` | 1 |
| GET | homes/current | 1 | `HomeTests.Home_Lifecycle` | 1 |
| GET | homes/icons | 1 | `HomeTests.HomeIcons_AreListed` | 1 |
| PUT | homes/{homeId}/datasource | 1 | needs a broker | 2 (#279) |
| DELETE | homes/{homeId}/datasource | 1 | needs a broker | 2 (#279) |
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
| POST | datasources/brokers | 1 | none yet | 2 (#279) |
| POST | datasources/brokers/{brokerId}/subscriptions | 1 | none yet | 2 (#279) |
| DELETE | datasources/brokers/{brokerId} | 1 | none yet | 2 (#279) |
| DELETE | datasources/brokers/{brokerId}/subscriptions/{subscriptionId} | 1 | none yet | 2 (#279) |
| GET | datasources/brokers/{brokerId} | 1 | none yet | 2 (#279) |
| GET | datasources/brokers | 2 | none yet | 2 (#279) |
| GET | datasources/brokers | 1 | none yet | 2 (#279) |
| GET | datasources/brokers/{brokerId}/subscriptions | 2 | none yet | 2 (#279) |
| GET | datasources/brokers/{brokerId}/subscriptions | 1 | none yet | 2 (#279) |
| PATCH | datasources/brokers/{brokerId} | 1 | none yet | 2 (#279) |
| GET | datasources/brokers/{brokerId}/clients | 1 | none yet | 2 (#279) |
| PATCH | datasources/brokers/{brokerId}/clients/restart | 1 | none yet | 2 (#279) |
| POST | datasources/brokers/{brokerId}/clients | 1 | none yet | 2 (#279) |
| DELETE | datasources/brokers/{brokerId}/clients | 1 | none yet | 2 (#279) |
| GET | datasources/brokers/{brokerId}/sessions/{sessionId} | 1 | none yet | 2 (#279) |
| GET | datasources/brokers/{brokerId}/sessions | 1 | none yet | 2 (#279) |
| POST | devices/dashboards | 1 | none yet | 3 (#280) |
| DELETE | devices/dashboards/{dashboardId}/widgets/{widgetId} | 1 | none yet | 3 (#280) |
| DELETE | devices/dashboards/{dashboardId} | 1 | none yet | 3 (#280) |
| GET | devices/dashboards/{dashboardId}/display | 1 | none yet | 3 (#280) |
| GET | devices/dashboards/display | 2 | none yet | 3 (#280) |
| GET | devices/dashboards/display | 1 | none yet | 3 (#280) |
| GET | devices/dashboards/{dashboardId} | 1 | none yet | 3 (#280) |
| PUT | devices/dashboards/{dashboardId}/widgets | 1 | none yet | 3 (#280) |
| PATCH | devices/dashboards/{dashboardId} | 1 | none yet | 3 (#280) |
| POST | devices | 1 | none yet | 3 (#280) |
| DELETE | devices/{deviceId} | 1 | none yet | 3 (#280) |
| POST | devices/{deviceId}/tile/action | 1 | none yet | 3 (#280) |
| GET | devices/{deviceId}/display | 1 | none yet | 3 (#280) |
| GET | devices/display | 2 | none yet | 3 (#280) |
| GET | devices/display | 1 | none yet | 3 (#280) |
| GET | devices/icons | 1 | none yet | 3 (#280) |
| GET | devices/{deviceId} | 2 | none yet | 3 (#280) |
| GET | devices/{deviceId} | 1 | none yet | 3 (#280) |
| GET | devices | 1 | none yet | 3 (#280) |
| PATCH | devices/{deviceId} | 1 | none yet | 3 (#280) |
| POST | devices/operations | 1 | none yet | 3 (#280) |
| DELETE | devices/operations/{operationId} | 1 | none yet | 3 (#280) |
| GET | devices/operations/display | 1 | none yet | 3 (#280) |
| GET | devices/operations/{operationId} | 1 | none yet | 3 (#280) |
| PATCH | devices/operations/{operationId} | 1 | none yet | 3 (#280) |
| DELETE | devices/sharings/{deviceSharingId} | 1 | none yet | 3 (#280) |
| GET | devices/sharings | 1 | none yet | 3 (#280) |
| PUT | devices/sharings | 1 | none yet | 3 (#280) |
| POST | devices/widgets/{widgetId}/action | 1 | none yet | 3 (#280) |
| POST | devices/widgets | 1 | none yet | 3 (#280) |
| DELETE | devices/widgets/{widgetId} | 1 | none yet | 3 (#280) |
| GET | devices/widgets/display | 2 | none yet | 3 (#280) |
| GET | devices/widgets/display | 1 | none yet | 3 (#280) |
| GET | devices/widgets/types | 1 | none yet | 3 (#280) |
| GET | devices/widgets/{widgetId} | 1 | none yet | 3 (#280) |
| PUT | devices/widgets/{widgetId}/state | 1 | none yet | 3 (#280) |
| PATCH | devices/widgets/{widgetId} | 1 | none yet | 3 (#280) |
| PUT | automations/{automationId}/state | 1 | none yet | 4 (#281) |
| POST | automations | 1 | none yet | 4 (#281) |
| DELETE | automations/{automationId} | 1 | none yet | 4 (#281) |
| DELETE | automations/conditions/{conditionId} | 1 | none yet | 4 (#281) |
| DELETE | automations/results/{resultId} | 1 | none yet | 4 (#281) |
| GET | automations/display | 1 | none yet | 4 (#281) |
| GET | automations/{automationId} | 1 | none yet | 4 (#281) |
| PUT | automations/conditions/{automationId} | 1 | none yet | 4 (#281) |
| PUT | automations/results/{automationId} | 1 | none yet | 4 (#281) |
| PATCH | automations/{automationId} | 1 | none yet | 4 (#281) |

Not in this table: the other endpoints of `MapIdentityApi` (password reset, two-factor,
`manage/info`). They are decided when the Users coverage is completed.
