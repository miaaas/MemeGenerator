import React from 'react';

const UploadArea = ({ onImageUpload, fileInputRef }) => {
  const handleDrop = (event) => {
    event.preventDefault();
    const files = event.dataTransfer.files;
    if (files.length > 0) {
      onImageUpload(files[0]);
    }
  };

  const handleDragOver = (event) => {
    event.preventDefault();
  };

  return (
    <div className="card">
      <h2>📁 Upload Image</h2>
      <div 
        className="upload-area"
        onDrop={handleDrop}
        onDragOver={handleDragOver}
        onClick={() => fileInputRef.current?.click()}
      >
        <p className="upload-text">Click to upload or drag & drop</p>
        <p className="upload-subtext">PNG or JPG files only</p>
        <input
          ref={fileInputRef}
          type="file"
          accept="image/png,image/jpeg"
          onChange={(e) => onImageUpload(e.target.files[0])}
          style={{ display: 'none' }}
        />
      </div>
    </div>
  );
};

export default UploadArea;
