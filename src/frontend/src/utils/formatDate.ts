const ABSOLUTE_DATE_THRESHOLD_DAYS = 365

/**
 * Parse une date UTC depuis une string JSON qui peut ne pas avoir le suffixe 'Z'.
 * EF Core sérialise les DateTime MySQL sans 'Z', ce qui ferait interpréter la date
 * comme heure locale par new Date(). On force l'interprétation UTC.
 */
export function parseUtcDate(value: string | Date): Date {
  if (value instanceof Date) return value
  const str = String(value)
  return new Date(str.endsWith('Z') || str.includes('+') ? str : str + 'Z')
}

/**
 * Formate une date en relatif ("Aujourd'hui", "Hier", "Il y a X jours/semaines/mois")
 * et bascule vers la date en dur après ABSOLUTE_DATE_THRESHOLD_DAYS jours.
 */
export function formatRelativeDate(dateInput: string | Date): string {
  const date = typeof dateInput === 'string' ? new Date(dateInput) : dateInput
  const now = new Date()

  const today = new Date(now.getFullYear(), now.getMonth(), now.getDate())
  const target = new Date(date.getFullYear(), date.getMonth(), date.getDate())
  const diffDays = Math.floor((today.getTime() - target.getTime()) / (1000 * 60 * 60 * 24))

  if (diffDays === 0) return "Aujourd'hui"
  if (diffDays === 1) return 'Hier'
  if (diffDays < 7) return `Il y a ${diffDays} jours`

  const diffWeeks = Math.floor(diffDays / 7)
  if (diffDays < 30) return diffWeeks === 1 ? 'Il y a 1 semaine' : `Il y a ${diffWeeks} semaines`

  const diffMonths = Math.floor(diffDays / 30)
  if (diffDays < ABSOLUTE_DATE_THRESHOLD_DAYS) {
    return diffMonths === 1 ? 'Il y a 1 mois' : `Il y a ${diffMonths} mois`
  }

  return date.toLocaleDateString('fr-FR', { day: 'numeric', month: 'long', year: 'numeric' })
}
