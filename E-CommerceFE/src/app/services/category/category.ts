import { Injectable } from '@angular/core';
import { BaseService } from '../base.service';
import { AddCategory, Category } from '../../models/category.model';

@Injectable({
  providedIn: 'root'
})
export class CategoryService extends BaseService<Category, AddCategory> {
  protected override endpoint: string = "Category";

}
