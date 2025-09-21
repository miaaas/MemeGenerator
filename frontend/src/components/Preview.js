import React, { useEffect, useRef } from 'react';

const Preview = ({ previewImage, loading, image }) => {
  const previewRef = useRef(null);

  useEffect(() => {
    let ticking = false;
    
    const handleScroll = () => {
      if (!ticking) {
        requestAnimationFrame(() => {
          if (previewRef.current) {
            const rect = previewRef.current.getBoundingClientRect();
            const uploadArea = document.querySelector('.upload-area');
            
            if (uploadArea) {
              const uploadRect = uploadArea.getBoundingClientRect();
              const shouldBeSticky = uploadRect.bottom <= 20;
              
              if (shouldBeSticky && previewRef.current.style.position !== 'fixed') {
                previewRef.current.style.position = 'fixed';
                previewRef.current.style.top = '20px';
                previewRef.current.style.left = uploadRect.left + 'px';
                previewRef.current.style.width = uploadRect.width + 'px';
                previewRef.current.style.zIndex = '10';
              } else if (!shouldBeSticky && previewRef.current.style.position === 'fixed') {
                previewRef.current.style.position = 'static';
                previewRef.current.style.top = 'auto';
                previewRef.current.style.left = 'auto';
                previewRef.current.style.width = 'auto';
                previewRef.current.style.zIndex = 'auto';
              }
            }
          }
          ticking = false;
        });
        ticking = true;
      }
    };

    window.addEventListener('scroll', handleScroll);
    return () => window.removeEventListener('scroll', handleScroll);
  }, []);

  if (loading) {
    return (
      <div ref={previewRef} className="card">
        <h2>👁️ Preview</h2>
        <div className="loading">
          <p>Generating preview...</p>
        </div>
      </div>
    );
  }

  if (!loading && !previewImage && image) {
    return (
      <div ref={previewRef} className="card">
        <h2>👁️ Preview</h2>
        <div className="loading">
          <p>Loading preview...</p>
        </div>
      </div>
    );
  }

  if (previewImage) {
    return (
      <div ref={previewRef} className="card">
        <h2>👁️ Preview</h2>
        <div className="preview-container">
          <img src={previewImage} alt="Preview" className="preview-image" />
        </div>
      </div>
    );
  }

  return null;
};

export default Preview;
