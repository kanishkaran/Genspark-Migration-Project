import { Injectable } from '@angular/core';
import { BaseService } from '../base.service';
import { AddProduct, ProductModel } from '../../models/product.model';

@Injectable({
  providedIn: 'root'
})
export class ProductService extends BaseService<ProductModel, AddProduct>{
  protected override endpoint: string = 'Product';
  
}
