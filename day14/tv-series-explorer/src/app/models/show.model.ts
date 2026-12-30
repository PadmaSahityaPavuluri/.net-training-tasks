
export interface Show {
  id: number;
  name: string;
  language: string | null;
  genres: string[];
  status: string;
  runtime: number | null;
  premiered: string | null;
  summary: string | null;

  rating: {
    average: number | null;
  };

  image: {
    medium: string;
    original: string;
  } | null;

  network: {
    name: string;
  } | null;

  webChannel: {
    name: string;
  } | null;

  officialSite: string | null;
  type: string;
  url: string;
}
