
export interface Student {
  id: number;
  name: string;
  rollNumber: string;
  department: string;
  image: string;
  email: string;
}

export const STUDENTS: Student[] = [
  {
    id: 101,
    name: 'Rahul Kumar',
    rollNumber: 'CSE001',
    department: 'CSE',
    image: 'https://i.pravatar.cc/150?img=12',
    email: 'rahul@gmail.com'
  },
  {
    id: 102,
    name: 'Priya Sharma',
    rollNumber: 'ECE002',
    department: 'ECE',
    image: 'https://i.pravatar.cc/150?img=47',
    email: 'priya@gmail.com'
  },
  {
    id: 103,
    name: 'Arjun Reddy',
    rollNumber: 'IT003',
    department: 'IT',
    image: 'https://i.pravatar.cc/150?img=13',
    email: 'arjun@gmail.com'
  },
  {
    id: 104,
    name: 'Sneha Rao',
    rollNumber: 'CSE004',
    department: 'CSE',
    image: 'https://i.pravatar.cc/150?img=44',
    email: 'sneha@gmail.com'
  },
  {
    id: 105,
    name: 'Kiran Kumar',
    rollNumber: 'ECE005',
    department: 'ECE',
    image: 'https://i.pravatar.cc/150?img=15',
    email: 'kiran@gmail.com'
  },
  {
    id: 106,
    name: 'Divya Reddy',
    rollNumber: 'IT006',
    department: 'IT',
    image: 'https://i.pravatar.cc/150?img=45',
    email: 'divya@gmail.com'
  }
];