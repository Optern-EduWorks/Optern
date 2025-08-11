/** @type {import('tailwindcss').Config} */
module.exports = {
  content: ['./src/**/*.{html,ts}'],
  theme: {
    extend: {
      colors: {
        optern: {
          primary: {
            50: '#f5f7ff',
            100: '#e9edff',
            200: '#d3dbff',
            300: '#aebcff',
            400: '#7d93ff',
            500: '#556cff',
            600: '#3c51f1',
            700: '#2e3fcb',
            800: '#2835a1',
            900: '#262f7f',
          },
          accent: '#FF41F8',
          gradientStart: '#F0060B',
          gradientMid: '#CC26D5',
          gradientEnd: '#7702FF'
        }
      },
      backgroundImage: {
        'optern-hero': 'linear-gradient(135deg, #F0060B 0%, #CC26D5 50%, #7702FF 100%)'
      }
    },
  },
  plugins: [],
};