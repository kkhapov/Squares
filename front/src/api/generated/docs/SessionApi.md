# SessionApi

All URIs are relative to *http://localhost*

| Method | HTTP request | Description |
|------------- | ------------- | -------------|
| [**sessionGameIdPost**](SessionApi.md#sessiongameidpost) | **POST** /session/{gameId} |  |
| [**sessionSessionIdDelete**](SessionApi.md#sessionsessioniddelete) | **DELETE** /session/{sessionId} |  |
| [**sessionSessionIdMovesPost**](SessionApi.md#sessionsessionidmovespost) | **POST** /session/{sessionId}/moves |  |



## sessionGameIdPost

> SessionDto sessionGameIdPost(gameId)



### Example

```ts
import {
  Configuration,
  SessionApi,
} from '';
import type { SessionGameIdPostRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const api = new SessionApi();

  const body = {
    // string
    gameId: gameId_example,
  } satisfies SessionGameIdPostRequest;

  try {
    const data = await api.sessionGameIdPost(body);
    console.log(data);
  } catch (error) {
    console.error(error);
  }
}

// Run the test
example().catch(console.error);
```

### Parameters


| Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **gameId** | `string` |  | [Defaults to `undefined`] |

### Return type

[**SessionDto**](SessionDto.md)

### Authorization

No authorization required

### HTTP request headers

- **Content-Type**: Not defined
- **Accept**: `text/plain`, `application/json`, `text/json`


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Created |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


## sessionSessionIdDelete

> sessionSessionIdDelete(sessionId)



### Example

```ts
import {
  Configuration,
  SessionApi,
} from '';
import type { SessionSessionIdDeleteRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const api = new SessionApi();

  const body = {
    // string
    sessionId: 38400000-8cf0-11bd-b23e-10b96e4ef00d,
  } satisfies SessionSessionIdDeleteRequest;

  try {
    const data = await api.sessionSessionIdDelete(body);
    console.log(data);
  } catch (error) {
    console.error(error);
  }
}

// Run the test
example().catch(console.error);
```

### Parameters


| Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **sessionId** | `string` |  | [Defaults to `undefined`] |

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


## sessionSessionIdMovesPost

> SquaresState sessionSessionIdMovesPost(sessionId, squaresMove)



### Example

```ts
import {
  Configuration,
  SessionApi,
} from '';
import type { SessionSessionIdMovesPostRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const api = new SessionApi();

  const body = {
    // string
    sessionId: 38400000-8cf0-11bd-b23e-10b96e4ef00d,
    // SquaresMove
    squaresMove: ...,
  } satisfies SessionSessionIdMovesPostRequest;

  try {
    const data = await api.sessionSessionIdMovesPost(body);
    console.log(data);
  } catch (error) {
    console.error(error);
  }
}

// Run the test
example().catch(console.error);
```

### Parameters


| Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **sessionId** | `string` |  | [Defaults to `undefined`] |
| **squaresMove** | [SquaresMove](SquaresMove.md) |  | |

### Return type

[**SquaresState**](SquaresState.md)

### Authorization

No authorization required

### HTTP request headers

- **Content-Type**: `application/json`, `text/json`, `application/*+json`
- **Accept**: `application/json`


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | Bad Request |  -  |
| **404** | Not Found |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)

