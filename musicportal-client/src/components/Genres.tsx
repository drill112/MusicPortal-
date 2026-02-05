import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { getGenres, createGenre, deleteGenre } from "../api/genres";
import { useState } from "react";

export default function Genres() {
  const qc = useQueryClient();
  const [name, setName] = useState("");

  const { data } = useQuery({
    queryKey: ["genres"],
    queryFn: getGenres
  });

  const create = useMutation({
    mutationFn: () => createGenre(name),
    onSuccess: () => {
      setName("");
      qc.invalidateQueries({ queryKey: ["genres"] });
    }
  });

  const remove = useMutation({
    mutationFn: deleteGenre,
    onSuccess: () => qc.invalidateQueries({ queryKey: ["genres"] })
  });

  return (
    <div>
      <h2>Genres</h2>

      <input value={name} onChange={e => setName(e.target.value)} />
      <button onClick={() => create.mutate()}>Add</button>

      <ul>
        {data?.map(g => (
          <li key={g.id}>
            {g.name}
            <button onClick={() => remove.mutate(g.id)}>X</button>
          </li>
        ))}
      </ul>
    </div>
  );
}
