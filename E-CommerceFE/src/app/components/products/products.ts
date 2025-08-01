import { Component } from '@angular/core';
import { ProductModel } from '../../models/product.model';
import { ProductService } from '../../services/product/product-service';
import { Product } from '../product/product';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-products',
  imports: [Product],
  templateUrl: './products.html',
  styleUrl: './products.css'
})
export class Products {
  products: ProductModel[] = [];

  category: string = ''
  constructor(private productService: ProductService, private route: ActivatedRoute) {
    this.category = this.route.snapshot.params['category']
  }

  ngOnInit() {
    this.route.params.subscribe(params => {
      this.category = params['category'] || '';
      console.log(this.category)
      this.loadProducts();
    });
  }

  loadProducts() {
    this.productService.getAll({ page: 1, pageSize: 100 }).subscribe({
      next: (data: any) => {
        this.products = data.$values;

        if (this.category) {
          this.products = this.products.filter(p => p.category === this.category);
        }
      }
    });
  }

}
