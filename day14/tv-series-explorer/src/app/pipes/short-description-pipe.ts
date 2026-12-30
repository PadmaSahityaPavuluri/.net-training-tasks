import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'shortDescription',
  standalone: true
})
export class ShortDescriptionPipe implements PipeTransform {

  transform(description: string | null, limit: number = 150): string {

    if (!description) {
      return 'No Description Available';
    }

    const cleanDescription = description.replace(/<[^>]*>/g, '');

    if (cleanDescription.length <= limit) {
      return cleanDescription;
    }

    return cleanDescription.substring(0, limit) + '...';
  }
}