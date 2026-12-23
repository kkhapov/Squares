# CheckApi

All URIs are relative to *http://localhost*

| Method | HTTP request | Description |
|------------- | ------------- | -------------|
| [**checkGet**](CheckApi.md#checkget) | **GET** /check |  |



## checkGet

> checkGet()



### Example

```ts
import {
  Configuration,
  CheckApi,
} from '';
import type { CheckGetRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const api = new CheckApi();

  try {
    const data = await api.checkGet();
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

