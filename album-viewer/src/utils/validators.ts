// validators.ts - small utility validators used in workshop

export function validateDateFrench(input: string): Date {
  // Expect format dd/mm/yyyy or d/m/yyyy
  const m = input.trim().match(/^(\d{1,2})\/(\d{1,2})\/(\d{4})$/);
  if (!m) throw new Error('Invalid date format');
  const day = parseInt(m[1], 10);
  const month = parseInt(m[2], 10) - 1; // JS months 0-11
  const year = parseInt(m[3], 10);
  const d = new Date(year, month, day);
  if (d.getFullYear() !== year || d.getMonth() !== month || d.getDate() !== day) {
    throw new Error('Invalid date value');
  }
  return d;
}

export function validateGUID(input: string): boolean {
  const re = /^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[1-5][0-9a-fA-F]{3}-[89abAB][0-9a-fA-F]{3}-[0-9a-fA-F]{12}$/;
  return re.test(input.trim());
}

export function validateIPv6(input: string): boolean {
  // A simple IPv6 validation using a permissive regex
  const re = /^(([0-9a-fA-F]{1,4}:){7}[0-9a-fA-F]{1,4}|(::)|(:(:[0-9a-fA-F]{1,4}){1,6}))$/;
  return re.test(input.trim());
}

export default { validateDateFrench, validateGUID, validateIPv6 };
