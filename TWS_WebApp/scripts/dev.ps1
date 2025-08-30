Param(
  [ValidateSet("build","up","down","logs","sh","clean")]
  [string]$Cmd = "up"
)

switch ($Cmd) {
  "build" { docker compose build }
  "up"    { docker compose up --remove-orphans }
  "down"  { docker compose down }
  "logs"  { docker compose logs -f }
  "sh"    { docker exec -it twsweb /bin/sh } # busybox/ash. If bash exists, change to bash
  "clean" {
    docker compose down -v
    docker image prune -f
    docker builder prune -f
  }
}