export function groupConsecutiveDates(dates: string[]): { start: string; end: string }[] {
  if (dates.length === 0) return []

  const sorted = [...dates].sort()
  const ranges: { start: string; end: string }[] = []
  let rangeStart = sorted[0]!
  let prev = rangeStart

  for (let i = 1; i < sorted.length; i++) {
    const current = sorted[i]!
    const prevDate = new Date(prev)
    prevDate.setDate(prevDate.getDate() + 1)
    const expectedNext = prevDate.toISOString().substring(0, 10)

    if (current === expectedNext) {
      prev = current
    } else {
      ranges.push({ start: rangeStart, end: prev })
      rangeStart = current
      prev = current
    }
  }
  ranges.push({ start: rangeStart, end: prev })

  return ranges
}

export function findUnavailabilityIdsForDates(
  dates: Set<string>,
  manuals: { id: number; startDate: string; endDate: string }[],
): number[] {
  const ids = new Set<number>()
  for (const date of dates) {
    for (const u of manuals) {
      const start = u.startDate.substring(0, 10)
      const end = u.endDate.substring(0, 10)
      if (date >= start && date <= end) {
        ids.add(u.id)
      }
    }
  }
  return [...ids]
}
