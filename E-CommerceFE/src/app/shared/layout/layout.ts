import { Component } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { AuthService } from '../../services/auth/auth.service';
import { CategoryService } from '../../services/category/category';
import { Category } from '../../models/category.model';

@Component({
  selector: 'app-layout',
  standalone: true,
  imports: [RouterOutlet, RouterLink],
  templateUrl: './layout.html',
  styleUrl: './layout.css'
})
export class Layout {
  categoryData: Category[] = [];

  constructor(private authService: AuthService, 
        private router: Router,
        private categoryService: CategoryService
  ) { }

  ngOnInit( ) {
        this.categoryService.getAll({page: 1, pageSize: 100}).subscribe({
      next: (data : any) => {
        console.log(data.$values)
        this.categoryData = data.$values;
      },
      error: (err) => {
        alert(err.message);
      }
    })
  }

  logout(){

    this.authService.logout();
    this.router.navigate(['/'])
  
  }
}
