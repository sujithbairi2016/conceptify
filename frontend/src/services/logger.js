import axios from 'axios';

const LOG_CONFIG = {
  enabled: true,
  type: 'api', // 'api', 'console', 'both'
  apiEndpoint: process.env.REACT_APP_API_URL || 'http://localhost:5000/api'
};

class Logger {
  getUserId() {
    return localStorage.getItem('userId') || 'anonymous';
  }

  getUserEmail() {
    return localStorage.getItem('userEmail') || 'unknown';
  }

  async logAction(action, page, data = null) {
    if (!LOG_CONFIG.enabled) return;

    const logEntry = {
      timestamp: new Date().toISOString(),
      userId: this.getUserId(),
      userEmail: this.getUserEmail(),
      action,
      page,
      data,
      userAgent: navigator.userAgent,
      screenResolution: `${window.screen.width}x${window.screen.height}`
    };

    if (LOG_CONFIG.type === 'console' || LOG_CONFIG.type === 'both') {
      console.log('[USER ACTION]', logEntry);
    }

    if (LOG_CONFIG.type === 'api' || LOG_CONFIG.type === 'both') {
      try {
        await axios.post(`${LOG_CONFIG.apiEndpoint}/log/action`, logEntry);
      } catch (err) {
        console.error('Failed to send log to API', err);
      }
    }
  }

  async logButtonClick(buttonName, page, additionalData = null) {
    await this.logAction(`Button Click: ${buttonName}`, page, additionalData);
  }

  async logPageView(pageName) {
    await this.logAction('Page View', pageName);
  }

  async logSearch(query, resultsCount) {
    await this.logAction('Search', 'Search', { query, resultsCount });
  }

  async logError(error, page, context = null) {
    const logEntry = {
      timestamp: new Date().toISOString(),
      userId: this.getUserId(),
      action: 'Error',
      page,
      error: error.message || error,
      stack: error.stack,
      context
    };

    console.error('[ERROR]', logEntry);

    if (LOG_CONFIG.type === 'api' || LOG_CONFIG.type === 'both') {
      try {
        await axios.post(`${LOG_CONFIG.apiEndpoint}/log/error`, logEntry);
      } catch (err) {
        console.error('Failed to send error log', err);
      }
    }
  }

  async logFormSubmit(formName, page, data = null) {
    await this.logAction(`Form Submit: ${formName}`, page, data);
  }

  async logNavigation(from, to) {
    await this.logAction('Navigation', to, { from });
  }
}

export default new Logger();
