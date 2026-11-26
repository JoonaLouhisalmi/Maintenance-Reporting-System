export function issueStatusLabel(
  status: string
): string {
  switch (status) {
    case 'NEW':
      return 'Uusi';

    case 'IN_PROGRESS':
      return 'Työn alla';

    case 'DONE':
      return 'Valmis';

    case 'CANCELLED':
      return 'Peruutettu';

    default:
      return status;
  }
}