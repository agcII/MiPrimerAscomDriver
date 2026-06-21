// Firmware base para Teensy 4.1
// Protocolo ASCII por linea (\n):
// M<N> -> OK
// P    -> <N>
// S    -> 0|1
// H    -> OK
// T    -> <float> o NA
// X    -> <N>

static const long SERIAL_BAUD = 115200;
static const int MAX_STEP = 100000;
static const int STEP_INTERVAL_MS = 2;
static const int STEP_SIZE = 10;

int currentPosition = 0;
int targetPosition = 0;
bool isMoving = false;

String inputLine;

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
      // Temperatura no implementada en este firmware base.
      Serial.println("NA");
      return;

    case 'X':
      Serial.println(MAX_STEP);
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
  inputLine.reserve(64);
}

void loop()
{
  readSerialLines();
  processMotion();
}
