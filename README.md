# 🚀 gRPC Example in .NET Core

A simple example demonstrating **gRPC communication** between a .NET Core Server and a Console Client.

This project shows how to:
- Define a gRPC service using Protocol Buffers
- Implement the service in ASP.NET Core
- Call it from a gRPC client app
- Understand how gRPC differs from traditional REST APIs

---

## 🧩 Project Structure


---

## ⚙️ Technologies Used

- **.NET 8 / .NET Core**
- **gRPC**
- **Protocol Buffers (protobuf)**
- **HTTP/2**
- **C#**

---

## 🧠 About gRPC

gRPC is a high-performance **RPC (Remote Procedure Call)** framework developed by Google.  
It’s **not a standalone protocol**, but rather a system built on top of:
- **HTTP/2** → for transport (supports multiplexing & streaming)
- **Protocol Buffers (protobuf)** → for fast, typed serialization

Compared to REST:
| Feature | REST | gRPC |
|----------|-------|-------|
| Transport | HTTP/1.1 | HTTP/2 |
| Serialization | JSON/XML | Protocol Buffers |
| Speed | Slower | Much faster |
| Streaming | Limited | Full duplex supported |
| Typing | Text-based | Strongly typed |

---

## 🧰 How to Run

### 1️⃣ Run the Server
```bash
cd GrpcServer
dotnet run
