# Resource icon catalogs

Authenticated V1 requests to `GET /api/v1/homes/icons` and `GET /api/v1/devices/icons` return ordered arrays of icon metadata. Each item contains exactly `key` and `labelKey`:

```json
[
  { "key": "home-outline", "labelKey": "icons.homes.home-outline" }
]
```

The label key format is `icons.{resource}.{key}`. The complete ordered Home and Device key/label contract, plus client-only symbol and English label references, is recorded in [resource-icon-contract.json](resource-icon-contract.json). The HTTP response contains only `key` and `labelKey`; `symbol` and `labelEn` are not API fields.

This intentionally changes the existing V1 response from strings to objects. Clients that consume these endpoints must be updated together with the backend. Resource create and update requests continue to send the existing `icon` key string, and that key is stored unchanged.
