import { Injectable } from '@angular/core';
import { BaseService } from '../base.service';
import { AddColor, ColorModel } from '../../models/color.model';

@Injectable({
  providedIn: 'root'
})
export class ColorService extends BaseService<ColorModel, AddColor> {
  protected override endpoint: string = 'color';

}
