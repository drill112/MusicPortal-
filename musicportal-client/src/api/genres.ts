import { api } from "./axios";

export interface Genre {
  id: number;
  name: string;
}

export const getGenres = async (): Promise<Genre[]> => {
  const res = await api.get("/genres");
  return res.data;
};

export const createGenre = async (name: string) => {
  return api.post("/genres", { name });
};

export const deleteGenre = async (id: number) => {
  return api.delete(`/genres/${id}`);
};
