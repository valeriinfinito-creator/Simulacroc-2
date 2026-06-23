import os
import base64
import anthropic
from fastapi import FastAPI, UploadFile, File, HTTPException
from pydantic import BaseModel

app = FastAPI(title="LogiTrack AI Service")
client = anthropic.Anthropic(api_key=os.getenv("ANTHROPIC_API_KEY"))

class ValidationResult(BaseModel):
    result: str  # Approved, Rejected, PendingReview
    receiver_name: str | None = None
    receiver_id_number: str | None = None
    guide_number: str | None = None
    reception_date: str | None = None
    confidence: float = 0.0
    notes: str | None = None

@app.get("/health")
def health():
    return {"status": "ok", "service": "ai-service"}

@app.post("/validate-delivery", response_model=ValidationResult)
async def validate_delivery(file: UploadFile = File(...)):
    if not file.content_type.startswith("image/"):
        raise HTTPException(400, "Solo se aceptan imágenes")

    contents = await file.read()
    if len(contents) > 10 * 1024 * 1024:
        raise HTTPException(400, "Imagen demasiado grande, máximo 10MB")

    image_b64 = base64.standard_b64encode(contents).decode("utf-8")
    media_type = file.content_type

    try:
        message = client.messages.create(
            model="claude-opus-4-6",
            max_tokens=1024,
            messages=[
                {
                    "role": "user",
                    "content": [
                        {
                            "type": "image",
                            "source": {
                                "type": "base64",
                                "media_type": media_type,
                                "data": image_b64,
                            },
                        },
                        {
                            "type": "text",
                            "text": """Eres un sistema de validación de entregas logísticas.
Analiza esta imagen de una guía o comprobante de entrega firmado.

Extrae la siguiente información si está visible:
1. Nombre del receptor
2. Número de identificación del receptor
3. Fecha de recepción
4. Número de guía

Responde ÚNICAMENTE en este formato JSON, sin texto adicional:
{
  "result": "Approved" | "Rejected" | "PendingReview",
  "receiver_name": "nombre o null",
  "receiver_id_number": "número o null",
  "guide_number": "número o null",
  "reception_date": "fecha o null",
  "confidence": 0.0 a 1.0,
  "notes": "observaciones o null"
}

Criterios:
- Approved: imagen clara, firma visible, datos legibles
- Rejected: imagen ilegible, sin firma, documento inválido
- PendingReview: imagen parcialmente legible o datos incompletos"""
                        }
                    ],
                }
            ],
        )

        import json
        response_text = message.content[0].text.strip()
        data = json.loads(response_text)
        return ValidationResult(**data)

    except json.JSONDecodeError:
        return ValidationResult(
            result="PendingReview",
            notes="No se pudo parsear la respuesta de IA",
            confidence=0.0
        )
    except Exception as e:
        raise HTTPException(500, f"Error en validación: {str(e)}")