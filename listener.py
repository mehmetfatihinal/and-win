import socket
from win10toast import ToastNotifier

HOST = "0.0.0.0"   # Her IP’den bağlantı kabul et
PORT = 5050        # Android tarafıyla aynı olmalı

toaster = ToastNotifier()

server = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
server.bind((HOST, PORT))
server.listen(1)
print("Dinleniyor...")

while True:
    client, addr = server.accept()
    print(f"Bağlantı: {addr}")
    data = client.recv(1024).decode("utf-8")
    if data:
        print(f"Gelen veri: {data}")
        toaster.show_toast("Gelen Arama", data, duration=5)
    client.close()
