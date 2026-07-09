import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ChatService } from '../../services/chat.service';

interface Message {
  text: string;
  sender: 'user' | 'ai';
  timestamp: Date;
}

@Component({
  selector: 'app-chat',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './chat.component.html',
  styleUrl: './chat.component.css',
})
export class ChatComponent {
  userInput: string = '';
  messages: any[] = [];
  isLoading: boolean = false;

  // Varsayılan mod 'customer'. Sol menüden değiştikçe bu değer 'financial' veya 'product' olacak.
  currentMode: string = 'Customer';
  currentTitle: string = 'Müşteri Yönetim Asistanı';

  constructor(private chatService: ChatService) {
    this.loadWelcomeMessage();
  }

  changeMode(mode: string, title: string) {
    this.currentMode = mode;
    this.currentTitle = title;
    this.messages = []; // Ekranı temizle
    this.loadWelcomeMessage();
  }

  loadWelcomeMessage() {
    this.messages.push({
      text: `Merhaba! ${this.currentTitle} modundasınız. Bu birimle ilgili sorularınızı sorabilirsiniz.`,
      sender: 'ai'
    });
  }

  send() {
    if (!this.userInput.trim() || this.isLoading) return;

    const msg = this.userInput;
    this.messages.push({ text: msg, sender: 'user' });
    this.userInput = '';
    this.isLoading = true;

    // Dinamik olarak seçili controller'a gönderiyoruz
    this.chatService.sendMessage(msg, this.currentMode).subscribe({
      next: (res) => {
        this.messages.push({ text: res.response, sender: 'ai' });
        this.isLoading = false;
      },
      error: () => {
        this.messages.push({ text: 'Hata oluştu.', sender: 'ai' });
        this.isLoading = false;
      }
    });
  }

}
