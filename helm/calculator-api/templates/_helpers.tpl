{{/* Мітки, за якими Service і Deployment знаходять поди */}}
{{- define "calculator-api.selectorLabels" -}}
app.kubernetes.io/name: {{ .Chart.Name }}
app.kubernetes.io/instance: {{ .Release.Name }}
{{- end }}

{{/* Мітки всіх ресурсів чарту */}}
{{- define "calculator-api.labels" -}}
{{ include "calculator-api.selectorLabels" . }}
app.kubernetes.io/version: {{ .Values.image.tag | quote }}
app.kubernetes.io/managed-by: {{ .Release.Service }}
{{- end }}
