import { List, ListItem, ListItemText, Typography } from "@mui/material";
import axios from "axios";
import { useEffect, useState } from "react";

function App() {
  const [userEvents, setUserEvents] = useState<UserEvent[]>([]);

  useEffect(() => {
    axios
      .get<UserEvent[]>("https://localhost:5001/api/v1/UserEvents")
      .then((response) => setUserEvents(response.data));
  }, []);
  return (
    <>
      <Typography variant="h3">Event Base</Typography>
      <List>
        {userEvents.map((userEvent) => (
          <ListItem key={userEvent.id}>
            <ListItemText>{userEvent.title}</ListItemText>
          </ListItem>
        ))}
      </List>
    </>
  );
}

export default App;
