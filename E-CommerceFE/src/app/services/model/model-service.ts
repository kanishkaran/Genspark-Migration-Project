import { Injectable } from '@angular/core';
import { BaseService } from '../base.service';
import { AddModel, NewModel } from '../../models/models.model';

@Injectable({
  providedIn: 'root'
})
export class ModelService  extends BaseService<NewModel, AddModel>{
  protected override endpoint: string = 'Model';
  
}
