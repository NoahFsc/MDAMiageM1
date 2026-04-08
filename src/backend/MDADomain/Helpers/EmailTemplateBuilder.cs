namespace MDADomain.Helpers;

/// <summary>
/// Constructeur de template HTML partagé pour les emails transactionnels de la plateforme.
/// </summary>
public static class EmailTemplateBuilder
{
    /// <summary>
    /// Génère un email HTML avec header, corps, encart d'information et footer.
    /// </summary>
    /// <param name="pageTitle">Titre affiché dans la balise &lt;title&gt;.</param>
    /// <param name="firstName">Prénom du destinataire pour la salutation.</param>
    /// <param name="bodyText">Texte d'introduction du corps de l'email.</param>
    /// <param name="infoBoxContent">Contenu HTML de l'encart orange.</param>
    /// <param name="infoBoxTitle">Titre de l'encart orange (optionnel).</param>
    /// <param name="closingText">Phrase de clôture avant le footer (optionnel).</param>
    /// <param name="buttonLabel">Libellé du bouton d'action (optionnel, requiert buttonUrl).</param>
    /// <param name="buttonUrl">URL du bouton d'action (optionnel, requiert buttonLabel).</param>
    /// <param name="fallbackLinkUrl">URL du lien de secours affiché en bas de l'email (optionnel).</param>
    public static string Build(
        string pageTitle,
        string firstName,
        string bodyText,
        string infoBoxContent,
        string? infoBoxTitle = null,
        string? closingText = null,
        string? buttonLabel = null,
        string? buttonUrl = null,
        string? fallbackLinkUrl = null) => $$"""
        <!DOCTYPE html>
        <html lang="fr">
        <head>
          <meta charset="UTF-8" />
          <meta name="viewport" content="width=device-width, initial-scale=1.0" />
          <title>{{pageTitle}}</title>
          <link href="https://fonts.googleapis.com/css2?family=Figtree:wght@400;600;700&display=swap" rel="stylesheet" />
          <style>body, table, td, p, a { font-family: 'Figtree', 'Segoe UI', Arial, sans-serif; }</style>
        </head>
        <body style="margin:0;padding:0;background-color:#ffb82310;font-family:'Figtree','Segoe UI',Arial,sans-serif;">
          <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#ffb82310;padding:40px 0;">
            <tr>
              <td align="center">
                <table width="600" cellpadding="0" cellspacing="0" style="background-color:#ffffff;border-radius:12px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,0.08);">

                  <!-- Header -->
                  <tr>
                    <td style="background-color:#ffffff;padding:28px 40px;text-align:center;border-bottom:4px solid #f0a200;">
                      <img src="https://mda.devnest.fr/uploads/images/logo.png" alt="Logo Main dans l'Amiens" width="240" style="display:block;margin:0 auto 12px;" />
                    </td>
                  </tr>

                  <!-- Body -->
                  <tr>
                    <td style="padding:40px 40px 32px;">
                      <p style="color:#111827;font-size:16px;margin:0 0 16px;">Bonjour {{firstName}},</p>
                      <p style="color:#4b5563;font-size:15px;line-height:1.6;margin:0 0 24px;">
                        {{bodyText}}
                      </p>

                      {{(buttonLabel != null && buttonUrl != null ? $"""
                      <!-- Button -->
                      <table cellpadding="0" cellspacing="0" style="margin:0 auto 32px;">
                        <tr>
                          <td style="border-radius:8px;background-color:#2d4f2b;">
                            <a href="{buttonUrl}"
                               style="display:inline-block;padding:14px 32px;color:#ffffff;font-size:15px;font-weight:600;text-decoration:none;border-radius:8px;">
                              {buttonLabel}
                            </a>
                          </td>
                        </tr>
                      </table>
                      """ : "")}}

                      <!-- Info box -->
                      <table width="100%" cellpadding="0" cellspacing="0" style="margin:0 0 28px;">
                        <tr>
                          <td style="background-color:#ffb82310;border-left:4px solid #f0a200;border-radius:0 8px 8px 0;padding:16px 20px;">
                            {{(infoBoxTitle != null ? $"""<p style="color:#2d4f2b;font-size:14px;margin:0 0 6px;font-weight:600;">{infoBoxTitle}</p>""" : "")}}
                            <p style="color:#4b5563;font-size:14px;margin:0;line-height:1.7;">
                              {{infoBoxContent}}
                            </p>
                          </td>
                        </tr>
                      </table>

                      {{(fallbackLinkUrl != null ? $"""
                      <p style="color:#6b7280;font-size:12px;margin:0;word-break:break-all;">
                        Lien de secours : <a href="{fallbackLinkUrl}" style="color:#f0a200;">{fallbackLinkUrl}</a>
                      </p>
                      """ : closingText != null ? $"""
                      <p style="color:#4b5563;font-size:15px;line-height:1.6;margin:0;">
                        {closingText}
                      </p>
                      """ : "")}}
                    </td>
                  </tr>

                  <!-- Footer -->
                  <tr>
                    <td style="background-color:#2d4f2b;padding:24px 40px;text-align:center;">
                      <p style="color:#ffffff;font-size:12px;margin:0;">
                        © 2026 Main dans l'Amiens · Cet email a été envoyé automatiquement, merci de ne pas y répondre.
                      </p>
                    </td>
                  </tr>
                </table>
              </td>
            </tr>
          </table>
        </body>
        </html>
        """;
}
