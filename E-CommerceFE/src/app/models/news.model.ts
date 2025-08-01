


export interface NewsModel {
  newsId: number;
  userId: number;
  title: string;
  shortDescription: string;
  image: string;
  content: string;
  createdDate: string; 
  status: number;
}

export interface AddNews{
  userId: number;
  title: string;
  shortDescription: string;
  image: string;
  content: string;
  status: number;
}



