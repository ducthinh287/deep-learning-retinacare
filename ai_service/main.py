from fastapi import FastAPI, File, UploadFile, HTTPException
from model_service import engine
import uvicorn

app = FastAPI(title="Diabetic Retinopathy AI Service", version="1.0")

@app.get("/health")
def health_check():
    return {"status": "ok", "message": "Diabetic Retinopathy AI Service is running"}

@app.post("/predict")
async def predict(file: UploadFile = File(...)):
    if not file.content_type.startswith("image/"):
        raise HTTPException(status_code=400, detail="File uploaded must be an image")

    contents = await file.read()
    try:
        result = engine.predict(contents)
        return result
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

if __name__ == "__main__":
    uvicorn.run("main:app", host="127.0.0.1", port=8000, reload=False)
