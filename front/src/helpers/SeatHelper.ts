export class SeatHelper {
  static readonly RedSeat = 0
  static readonly BlueSeat = 1

  private static readonly cellColors: Record<number, string> = {
    [SeatHelper.RedSeat]: 'Red',
    [SeatHelper.BlueSeat]: 'Blue',
  }

  static color(seat: number): string {
    return SeatHelper.cellColors[seat] ?? 'White'
  }

  static dataTurn(seat: number): string {
    return SeatHelper.color(seat).toLowerCase()
  }

  static isSeat(currentSeat: number, seat: number): boolean {
    return currentSeat === seat
  }
}
