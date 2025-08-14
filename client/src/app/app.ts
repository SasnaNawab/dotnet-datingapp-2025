
import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { lastValueFrom } from 'rxjs';

@Component({
  selector: 'app-root',
  // imports: [RouterOutlet],
  imports: [],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {

  private http = inject(HttpClient);
  // constructor (private http: HttpClient){}

  // protected readonly title = signal('client');
  protected readonly title = 'Dating App';

  // protected members: any;   // if realod this will remove the output
  protected members = signal<any>([]);

  // ngOnInit(): void {
  //   this.http.get('https://localhost:5001/api/members').subscribe({
  //     // next:response=>console.log(response),
  //     // next: response => this.members = response, // if realod this will remove the output
  //     next: response => this.members.set(response),
  //     error: error => console.log(error),
  //     complete: () => console.log('Completed the http request')
  //   })
  // }
  async ngOnInit() {
    this.members.set(await this.getMembers()); 
  }

  async getMembers(){
    try {
      return await lastValueFrom(this.http.get('https://localhost:5001/api/members'));
    } catch (error) {
      console.log(error);
      throw error;
    }
  }
}
