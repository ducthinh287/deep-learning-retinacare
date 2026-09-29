import io
import os
import torch
import torch.nn as nn
from torchvision import models, transforms
from PIL import Image

# 5 nhan chuan ICDR
CLASS_NAMES = {
    0: "No DR (Binh thuong)",
    1: "Mild (Nhe - Vi phinh mach)",
    2: "Moderate (Trung binh - Xuat huyet)",
    3: "Severe (Nang - Thieu mau vong mac)",
    4: "Proliferative DR (Tang sinh - Nguy hiem)"
}

class DiabeticRetinopathyModel:
    def __init__(self, model_path: str = None):
        if model_path is None:
            base_dir = os.path.dirname(os.path.abspath(__file__))
            model_path = os.path.join(base_dir, "..", "vgg16_custom_model_diabetic_retinopathy.zip")
            if not os.path.exists(model_path):
                # Fallback to Models folder if user placed it there
                model_path = os.path.join(base_dir, "..", "Models", "vgg16_custom_model_diabetic_retinopathy.zip")

        print(f"[AI Service] Loading model from: {model_path}...")
        self.device = torch.device("cpu")
        
        # Khoi tao VGG-16 voi lop cuoi 5 outputs
        self.model = models.vgg16(weights=None)
        self.model.classifier[6] = nn.Linear(4096, 5)
        
        # Load state_dict tu file zip
        state_dict = torch.load(model_path, map_location=self.device)
        self.model.load_state_dict(state_dict)
        self.model.eval()
        print("[AI Service] Model loaded successfully!")

        # Pipeline tien xu ly anh chuan VGG16
        self.transform = transforms.Compose([
            transforms.Resize((224, 224)),
            transforms.ToTensor(),
            transforms.Normalize(
                mean=[0.485, 0.456, 0.406],
                std=[0.229, 0.224, 0.225]
            )
        ])

    def predict(self, image_bytes: bytes) -> dict:
        image = Image.open(io.BytesIO(image_bytes)).convert("RGB")
        tensor = self.transform(image).unsqueeze(0).to(self.device)

        with torch.no_grad():
            outputs = self.model(tensor)
            probs = torch.softmax(outputs, dim=1).squeeze(0)

        class_id = int(torch.argmax(probs).item())
        confidence = float(probs[class_id].item())

        all_probs = {CLASS_NAMES[i]: round(float(probs[i].item()) * 100, 2) for i in range(5)}

        return {
            "class_id": class_id,
            "diagnosis": CLASS_NAMES[class_id],
            "confidence": round(confidence * 100, 2),
            "probabilities": all_probs
        }

# Khoi tao singleton
engine = DiabeticRetinopathyModel()
