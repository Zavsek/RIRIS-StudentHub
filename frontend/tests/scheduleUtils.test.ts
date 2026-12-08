import { expect, it } from 'vitest'
import {
  formatDuration,
  getDayName,
  minutesToTime,
  timeToMinutes,
} from '../src/lib/scheduleUtils'

it('pretvori 08:30 v 510 minut od polnoči', () => {
  expect(timeToMinutes('08:30')).toBe(510)
})

it('pretvori polnoč v 0 minut', () => {
  expect(timeToMinutes('00:00')).toBe(0)
})

it('pretvori 65 minut v 01:05 z vodilnimi ničlami', () => {
  expect(minutesToTime(65)).toBe('01:05')
})

it('oblikuje trajanje, krajše od ene ure', () => {
  expect(formatDuration(45)).toBe('45 min')
})

it('oblikuje trajanje v celih urah', () => {
  expect(formatDuration(120)).toBe('2h')
})

it('oblikuje trajanje v urah in minutah', () => {
  expect(formatDuration(95)).toBe('1h 35min')
})

it('za sedmi dan vrne Nedelja', () => {
  expect(getDayName(7)).toBe('Nedelja')
})

it('za neznano številko dneva vrne rezervno oznako', () => {
  expect(getDayName(9)).toBe('Dan 9')
})