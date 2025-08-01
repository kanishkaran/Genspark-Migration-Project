import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormGroup, FormControl, Validators, ReactiveFormsModule } from '@angular/forms';
import { ContactUs } from '../../models/contact-us.model';
import { ContactUsService } from '../../services/contact-us/contact-us-service';

declare const grecaptcha: any;

@Component({
  selector: 'app-contact-us',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './contact-us.html',
  styleUrls: ['./contact-us.css']
})
export class ContactUsComponent {
  contactForm: FormGroup;



  constructor(private contactService: ContactUsService) {
    this.contactForm = new FormGroup({
      name: new FormControl('', Validators.required),
      email: new FormControl('', [Validators.required, Validators.email]),
      phone: new FormControl('', Validators.required),
      content: new FormControl('', Validators.required),
      userResponse: new FormControl('')
    });
  }

  onSubmit() {
    const reCaptchaResponse = grecaptcha.getResponse();
    this.onCaptchaResolved(reCaptchaResponse)
    if (this.contactForm.valid) {
      const payload: ContactUs = this.contactForm.value;
      this.contactService.create(payload).subscribe({
        next: () => {
          alert('Query submitted successfully!');
          this.contactForm.reset();
        },
        error: (err) => alert(err.message)
      });
    }
  }

  onCaptchaResolved(token: string) {
    this.contactForm.get('userResponse')?.setValue(token);
  }
}
