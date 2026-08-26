export function maskPhoneNumber(phone: string): string {
  if (!/^\d{11}$/.test(phone)) {
    return phone
  }

  return `${phone.slice(0, 3)}****${phone.slice(7)}`
}
