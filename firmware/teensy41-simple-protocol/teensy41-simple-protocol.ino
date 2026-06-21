// Firmware base para Teensy 4.1
// Protocolo ASCII por linea (\n):
// M<N> -> OK
// P    -> <N>
// S    -> 0|1
// H    -> OK
// T    -> <float>
// X    -> <N>
// I    -> <N>
// C    -> 0|1
// C0   -> OK
// C1   -> OK
// CLIENT <name> -> OK
// BYE  -> OK
// Q    -> 0|1,<name>

static const long SERIAL_BAUD = 115200;
static const int MAX_STEP = 100000;
static const int MAX_INCREMENT = 10000;
static const int STEP_INTERVAL_MS = 2;
static const int STEP_SIZE = 10;

int currentPosition = 0;
int targetPosition = 0;
bool isMoving = false;
bool tempCompEnabled = false;
float temperatureC = 21.5f;
bool sessionActive = false;
unsigned long lastRxMs = 0;
const unsigned long SESSION_TIMEOUT_MS = 5000UL;
String clientName;

String inputLine;

void markSessionAlive()
{
  sessionActive = true;
  lastRxMs = millis();
}

void endSession()
{
  sessionActive = false;
  clientName = "";
}

void updateSessionTimeout()
{
  if (sessionActive && (millis() - lastRxMs > SESSION_TIMEOUT_MS))
  {
    endSession();
  }
}

float readTemperatureC()
{
  // Simulacion sencilla: 20.0 .. 25.9 C en ciclo.
  unsigned long tick = (millis() / 1000UL) % 60UL;
  return 20.0f + (float)tick / 10.0f;
}

void clampTarget()
{
  if (targetPosition < 0) targetPosition = 0;
  if (targetPosition > MAX_STEP) targetPosition = MAX_STEP;
}

void processMotion()
{
  static unsigned long lastStepMs = 0;
  unsigned long now = millis();

  if (!isMoving) return;
  if ((now - lastStepMs) < (unsigned long)STEP_INTERVAL_MS) return;

  lastStepMs = now;

  if (currentPosition < targetPosition)
  {
    currentPosition += STEP_SIZE;
    if (currentPosition >= targetPosition)
    {
      currentPosition = targetPosition;
      isMoving = false;
    }
  }
  else if (currentPosition > targetPosition)
  {
    currentPosition -= STEP_SIZE;
    if (currentPosition <= targetPosition)
    {
      currentPosition = targetPosition;
      isMoving = false;
    }
  }
  else
  {
    isMoving = false;
  }
}

void handleCommand(const String& raw)
{
  if (raw.length() == 0)
  {
    return;
  }

  if (raw.startsWith("CLIENT "))
  {
    clientName = raw.substring(7);
    markSessionAlive();
    Serial.println("OK");
    return;
  }

  if (raw == "BYE")
  {
    endSession();
    Serial.println("OK");
    return;
  }

  if (raw == "Q")
  {
    Serial.print(sessionActive ? "1" : "0");
    Serial.print(",");
    Serial.println(clientName);
    return;
  }

  markSessionAlive();

  char cmd = raw.charAt(0);

  switch (cmd)
  {
    case 'M':
    {
      if (raw.length() == 1)
      {
        Serial.println("ERR");
        return;
      }

      long p = raw.substring(1).toInt();
      long delta = p - (long)currentPosition;
      if (delta < 0) delta = -delta;
      if (delta > (long)MAX_INCREMENT)
      {
        Serial.println("ERR");
        return;
      }

      targetPosition = (int)p;
      clampTarget();
      isMoving = (targetPosition != currentPosition);
      Serial.println("OK");
      return;
    }

    case 'P':
      Serial.println(currentPosition);
      return;

    case 'S':
      Serial.println(isMoving ? "1" : "0");
      return;

    case 'H':
      targetPosition = currentPosition;
      isMoving = false;
      Serial.println("OK");
      return;

    case 'T':
      temperatureC = readTemperatureC();
      Serial.println(temperatureC, 1);
      return;

    case 'X':
      Serial.println(MAX_STEP);
      return;

    case 'I':
      Serial.println(MAX_INCREMENT);
      return;

    case 'C':
      if (raw.length() == 1)
      {
        Serial.println(tempCompEnabled ? "1" : "0");
        return;
      }

      if (raw == "C0")
      {
        tempCompEnabled = false;
        Serial.println("OK");
        return;
      }

      if (raw == "C1")
      {
        tempCompEnabled = true;
        Serial.println("OK");
        return;
      }

      Serial.println("ERR");
      return;

    default:
      Serial.println("ERR");
      return;
  }
}

void readSerialLines()
{
  while (Serial.available() > 0)
  {
    char c = (char)Serial.read();

    if (c == '\r')
    {
      continue;
    }

    if (c == '\n')
    {
      handleCommand(inputLine);
      inputLine = "";
      continue;
    }

    if (inputLine.length() < 63)
    {
      inputLine += c;
    }
  }
}

void setup()
{
  Serial.begin(SERIAL_BAUD);
  while (!Serial && millis() < 2000)
  {
    // Espera breve para USB CDC.
  }

  currentPosition = 0;
  targetPosition = 0;
  isMoving = false;
  endSession();
  inputLine.reserve(64);
  clientName.reserve(32);
}

void loop()
{
  readSerialLines();
  processMotion();
  updateSessionTimeout();
}
