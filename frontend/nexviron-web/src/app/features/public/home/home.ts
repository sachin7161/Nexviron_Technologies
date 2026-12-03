
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.scss'
})
export class Home {
  readonly services = [
    {
      number: '01',
      icon: '⌘',
      title: 'Custom Software Development',
      description: 'Purpose-built software designed around your business goals and workflows.'
    },
    {
      number: '02',
      icon: '▣',
      title: 'Web Application Development',
      description: 'Secure, scalable and responsive web applications for modern businesses.'
    },
    {
      number: '03',
      icon: '{ }',
      title: 'API & Backend Development',
      description: 'Reliable APIs and backend systems built for performance and growth.'
    },
    {
      number: '04',
      icon: '↗',
      title: 'Digital Transformation',
      description: 'Practical technology solutions that simplify processes and improve efficiency.'
    }
  ];

  readonly technologies = [
    'Angular', 'ASP.NET Core', 'C#', 'SQL Server',
    'TypeScript', 'REST APIs', 'Azure', 'Git'
  ];

  readonly projects = [
    {
      category: 'BUSINESS SOLUTIONS',
      title: 'Enterprise Management System',
      description: 'Streamlined workflows and centralized business information.',
      number: '01'
    },
    {
      category: 'WEB APPLICATION',
      title: 'Digital Service Platform',
      description: 'A modern foundation for connected digital services.',
      number: '02'
    },
    {
      category: 'CUSTOM DEVELOPMENT',
      title: 'Data & Operations Portal',
      description: 'A unified interface for managing operational data.',
      number: '03'
    }
  ];
}
