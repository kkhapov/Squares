
# SquaresState


## Properties

Name | Type
------------ | -------------
`board` | Array&lt;Array&lt;number&gt;&gt;
`currentPlayer` | number
`decks` | Array&lt;Array&lt;SquaresDeckPiece&gt;&gt;
`scores` | { [key: string]: number; }

## Example

```typescript
import type { SquaresState } from ''

// TODO: Update the object below with actual values
const example = {
  "board": null,
  "currentPlayer": null,
  "decks": null,
  "scores": null,
} satisfies SquaresState

console.log(example)

// Convert the instance to a JSON string
const exampleJSON: string = JSON.stringify(example)
console.log(exampleJSON)

// Parse the JSON string back to an object
const exampleParsed = JSON.parse(exampleJSON) as SquaresState
console.log(exampleParsed)
```

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


