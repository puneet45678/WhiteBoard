import { useEffect, useRef, useState } from "react";
import * as signalR from "@microsoft/signalr";

function App() {
  const [connection, setConnection] = useState(null);
  const [connected, setConnected] = useState(false);
  const [strokes, setStrokes] = useState([]);
  const canvasRef = useRef(null);
  const [drawing, setDrawing] = useState(false);
  const [currentStroke, setCurrentStroke] = useState(null);
  const [roomIdInput, setRoomIdInput] = useState("");
  const [currentRoom, setCurrentRoom] = useState(null);
  const [userName, setUserName] = useState("");
  const [registered, setRegistered] = useState(false);
  const [chatMessages, setChatMessages] = useState([]);
  const [chatInput, setChatInput] = useState("");
  const [isDrawer, setIsDrawer] = useState(false);
  const [secretWord , setSecretWord] = useState("");
  const [maskedWord , setMaskedWord] = useState("");
  const [roundEndTime, setRoundEndTime] = useState(null);
  const [isRoundActive, setIsRoundActive] = useState(false);


  useEffect(() => {
    const conn = new signalR.HubConnectionBuilder()
      .withUrl("http://localhost:5078/hubs/draw")
      .withAutomaticReconnect()
      .build();
    
    const onUserJoined = user => {
      console.log(`${user.userName} joined the room`);
    };

    const onUserLeft = name => {
      console.log(`${name} left the room`);
    };
    const onLoadCanvas = strokes => setStrokes(strokes);
    const onReceiveStroke = stroke =>
      setStrokes(prev => [...prev, stroke]);
    const onClearCanvas = () => setStrokes([]);
    

    conn.on("UserJoined", onUserJoined);
    conn.on("UserLeft", onUserLeft);
    conn.on("LoadCanvas", onLoadCanvas);
    conn.on("ReceiveStroke", onReceiveStroke);
    conn.on("ClearCanvas", onClearCanvas);


    conn.start()
      .then(() => {
        console.log("Connected", conn.connectionId);
        setConnected(true);
        setConnection(conn);
      })
      .catch(err => console.error(err));

    return () => {
    conn.off("UserJoined", onUserJoined);
    conn.off("UserLeft", onUserLeft);
    conn.off("LoadCanvas", onLoadCanvas);
    conn.off("ReceiveStroke", onReceiveStroke);
    conn.off("ClearCanvas", onClearCanvas);
    conn.stop();
  };
  }, []);

  // Draw canvas 

  useEffect(() => {
  const canvas = canvasRef.current;
  if (!canvas) return;

  const ctx = canvas.getContext("2d");
  ctx.clearRect(0, 0, canvas.width, canvas.height);

  const drawStroke = stroke => {
    if (stroke.points.length < 2) return;

    ctx.strokeStyle = stroke.color;
    ctx.lineWidth = stroke.width;
    ctx.beginPath();
    ctx.moveTo(stroke.points[0].x, stroke.points[0].y);

    for (let i = 1; i < stroke.points.length; i++) {
      ctx.lineTo(stroke.points[i].x, stroke.points[i].y);
    }

    ctx.stroke();
  };

  strokes.forEach(drawStroke);

  if (currentStroke) {
    drawStroke(currentStroke);
  }
}, [strokes, currentStroke]);

  useEffect(()=>{
    if(!connection) return ;

    var onReceiveMessage = msg =>{
      setChatMessages(prev => [...prev , msg]);
    }
    var onLoadChat = msgs =>{
      setChatMessages(msgs);
    }
    const onGameStateUpdated = state => {
        setIsDrawer(state.drawerConnectionId === connection.connectionId);
        setMaskedWord(state.maskedWord);
        setIsRoundActive(state.isActive);
        setRoundEndTime(state.roundEndTime);

        // clear secret word if I'm not drawer
        if (state.drawerConnectionId !== connection.connectionId) {
          setSecretWord("");
        }
      };
    const onRecieveWordToDraw = word => {
        setSecretWord(word);
        setMaskedWord("_".repeat(word.length));
      };
    connection.on("ReceiveMessage", onReceiveMessage);
    connection.on("LoadChat", onLoadChat);
    connection.on("GameStateUpdated", onGameStateUpdated);
    connection.on("ReceiveWordToDraw", onRecieveWordToDraw);

  return () => {
    connection.off("ReceiveMessage", onReceiveMessage);
    connection.off("LoadChat", onLoadChat);
    connection.off("GameStateUpdated", onGameStateUpdated);
    connection.off("ReceiveWordToDraw", onRecieveWordToDraw);
  };

  } , [connection])


  // DrawHub calls
  const createRoom = async () => {
    if(!connected) return;
    const newRoomId  = crypto.randomUUID().slice(0,8);
    setRoomIdInput(newRoomId);
    await connection.invoke("JoinRoom", newRoomId);
    setCurrentRoom(newRoomId);
  }
  const joinRoom = async () => {
    if (!connection || !roomIdInput) return;
    await connection.invoke("JoinRoom", roomIdInput);
    setCurrentRoom(roomIdInput);
  };

  const leaveRoom = async () => {
    if(!connected || !currentRoom) return;
    await connection.invoke("LeaveRoom", currentRoom);
    setCurrentRoom(null);
    setStrokes([]);
    setCurrentStroke(null);
    setChatMessages([]);
    setSecretWord("");
    setMaskedWord("");
    setIsDrawer(false);
    setIsRoundActive(false);
    setRoundEndTime(null);

  };

  // Canvas mouse handlers

  //start drawing
  const handleMouseDown = e => {
    if (!isDrawer || !currentRoom) return;
    setDrawing(true);

    const point = {
      x: e.nativeEvent.offsetX,
      y: e.nativeEvent.offsetY
    };

    setCurrentStroke({
      strokeId: crypto.randomUUID(),
      color: "#f5efefff",
      width: 2,
      points: [point],
      userId: null
    });
  };

  //end drawing
  const handleMouseUp = async () => {
    if (!drawing || !currentStroke || !connection) return;

    setDrawing(false);
    setStrokes(prev => [...prev, currentStroke]);
    await connection.invoke("SendStroke", currentRoom, currentStroke);
    setCurrentStroke(null);
  };

  //drawing in progress
   const handleMouseMove = e => {
    if (!drawing || !currentStroke || !isDrawer) return;

    const point = {
      x: e.nativeEvent.offsetX,
      y: e.nativeEvent.offsetY
    };

    setCurrentStroke(prev => ({
      ...prev,
      points: [...prev.points, point]
    }));
  };

  const sendMessage = async () => {
  if (!chatInput || !currentRoom) return;
  // const localMsg = {
  //   userName,
  //   message: chatInput,
  //   color: "#4caf50" // or user color
  // };

  // setChatMessages(prev => [...prev, localMsg]);
  await connection.invoke("SendMessage", currentRoom, chatInput);
  setChatInput("");
};
  

  return (

    <>
    {!registered &&
        <div style={{marginBottom : 20}}>
          <h3>Enter Your Name</h3>
          <input
            placeholder="Your Name"
            value={userName}
            onChange={e=>setUserName(e.target.value)}
          />
          <button disabled={!userName || !connected}
           onClick={async () => {
            await connection.invoke("RegisterUser" , userName);
            setRegistered(true);
           }}
          >
            Continue
          </button>
        </div>
      }
    {registered && <div style={{ padding: 20 }}>
      <h2>SignalR Test Client</h2>
      
      <input 
        placeholder="Room Id"
        value={roomIdInput}
        onChange={e=>{setRoomIdInput(e.target.value)}}
      ></input>

      <button onClick={createRoom} disabled={!connected}>
        Create Room
      </button>

      <button onClick={joinRoom} disabled={!connected}>
        Join Room
      </button>

      <button onClick={leaveRoom} disabled={!currentRoom}>
        Leave Room
      </button>

      {currentRoom && (<p>Current Room: {currentRoom}</p>)}

      <div style={{ marginTop: 20 }}>
        {currentRoom && (
          <div style={{ marginBottom: 10 }}>
            {isDrawer && secretWord && (
              <h3>🎨 Your word: {secretWord}</h3>
            )}
            
            {!isDrawer && maskedWord && (
              <h3>❓ Guess the word: {maskedWord.split("").join(" ")}</h3>
            )}
          </div>
        )}
        <canvas

          ref={canvasRef}
          width={800}
          height={500}
          style={{ cursor: isDrawer ? "crosshair" : "not-allowed" , border: "1px solid black" }}
          onMouseDown={isDrawer ? handleMouseDown : undefined}
          onMouseUp={handleMouseUp}
          onMouseMove={handleMouseMove}
        />

      <div style={{ width: 300, border: "1px solid #ccc", padding: 10 }}>
      <h4>Room Chat</h4>

        <div style={{ height: 200, overflowY: "auto" }}>
          {chatMessages.map((m, i) => (
            <div key={i}>
              <strong style={{ color: m.color }}>
                {m.userName}:
              </strong>{" "}
              {m.message}
            </div>
          ))}
        </div>

        <input
          value={chatInput}
          onChange={e => setChatInput(e.target.value)}
          placeholder="Type message..."
        />
        <button onClick={sendMessage}>Send</button>
      </div>

      </div>
      
    </div>
    }
    </>
  );
}

export default App;
