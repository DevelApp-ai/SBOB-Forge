#include <sys/socket.h>
#include <arpa/inet.h>

int send_status(void)
{
    int fd = socket(AF_INET, SOCK_DGRAM, 0);
    struct sockaddr_in peer;
    peer.sin_port = htons(514);
    peer.sin_addr.s_addr = inet_addr("syslog.example.com");
    connect(fd, (struct sockaddr *)&peer, sizeof(peer));
    return 0;
}
