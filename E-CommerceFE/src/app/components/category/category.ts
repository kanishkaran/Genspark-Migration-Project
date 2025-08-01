import { Component, OnInit } from '@angular/core';
import { DataTableComponent } from '../../shared/data-table-component/data-table-component';
import { AuthService } from '../../services/auth/auth.service';
import { CategoryService } from '../../services/category/category';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-category',
  imports: [DataTableComponent, ReactiveFormsModule],
  templateUrl: './category.html',
  styleUrl: './category.css'
})
export class Category implements OnInit {

  categoryData: Category[] = [];
  isAdmin: boolean = false;
  columns = [
    { key: 'categoryId', label: 'Id' },
    { key: 'name', label: 'Name' }
  ];

  actions = [
    { key: 'delete', label: 'Delete', icon: 'bi bi-trash', showIf: (u: any) => !u.disabled }
  ];


  categoryForm: FormGroup;
  showAddForm = false;

  constructor(
    private authService: AuthService,
    private categoryService: CategoryService
  ) {
    this.categoryForm = new FormGroup({
      categoryName: new FormControl('', Validators.required)
    });
  }
  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories() {
    this.categoryService.getAll({ page: 1, pageSize: 100 }).subscribe({
      next: (data: any) => {
        console.log(data.$values)
        this.categoryData = data.$values;
        this.isAdmin = this.authService.isAdmin();
      },
      error: (err) => {
        alert(err.message);
      }
    })
  }



  handleAction({ action, row }: any) {
    console.log(`Action ${action}`, row);
    if (action == "delete" && confirm("Are you sure you want to delete?")) {
      this.categoryService.delete(row.categoryId).subscribe({
        next: () => {
          this.loadCategories();
        }
      })
    }
  }

  handleAdd() {
    this.showAddForm = !this.showAddForm
  }


  onCancel() {
    this.showAddForm = !this.showAddForm;
  }
  onSubmit() {
    if (this.categoryForm.valid) {
      this.categoryService.create(this.categoryForm.value).subscribe({
        next: () => {
          alert('Added Category');
          this.loadCategories();
          this.showAddForm = false;
        }
      })
    }
  }


}
