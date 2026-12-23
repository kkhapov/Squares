# LocalApi

All URIs are relative to *http://localhost*

| Method | HTTP request | Description |
|------------- | ------------- | -------------|
| [**localGet**](LocalApi.md#localget) | **GET** /local |  |



## localGet

> localGet()



### Example

```ts
import {
  Configuration,
  LocalApi,
} from '';
import type { LocalGetRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const api = new LocalApi();

  try {
    const data = await api.localGet();
    console.log(data);
  } catch (error) {
    console.error(error);
  }
}

// Run the test
example().catch(console.error);
```

### Parameters

This endpoint does not need any parameter.

### Return type

`void` (Empty response body)

### Authorization

No authorization required

### HTTP request headers

- **Content-Type**: Not defined
- **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)

