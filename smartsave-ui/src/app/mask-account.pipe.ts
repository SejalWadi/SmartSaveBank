import { Pipe, PipeTransform } from '@angular/core';

@Pipe({ name: 'maskAccount' })
export class MaskAccountPipe implements PipeTransform {
  transform(value: string | null | undefined, show = false): string {
    if (!value) return '';
    if (show) return value;
    return `${value.slice(0, 2)} •••• ${value.slice(-4)}`;
  }
}
