using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Configurazione Account Email
/// </summary>
[PrimaryKey("em_user", "em_email")]
[Table("emailconf")]
public partial class emailconf
{
    /// <summary>
    /// Cod. operatore di Operat corrispondente 
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string em_user { get; set; } = null!;

    /// <summary>
    /// ind. az. di posta el.
    /// </summary>
    [Key]
    [StringLength(100)]
    [Unicode(false)]
    public string em_email { get; set; } = null!;

    /// <summary>
    /// nome utente per colegamento posta a server exchange 
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? em_exchuser { get; set; }

    /// <summary>
    /// password per l&apos;account di posta (solo organiz.. interna ditta) relativo a og_email
    /// </summary>
    [Unicode(false)]
    public string? em_pwdmail { get; set; }

    /// <summary>
    /// La password in ingresso deve essere protetta.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? em_authsecure { get; set; }

    /// <summary>
    /// S = per la ricezione della posta si usa IMAP, altrimenti POP3
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string em_useimap { get; set; } = null!;

    /// <summary>
    /// nome server di posta (solo organiz.. interna ditta) in entrata
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? em_nomeserv { get; set; }

    /// <summary>
    /// numero porta del  server di posta (solo organiz.. interna ditta) in entrata
    /// </summary>
    public int em_portaserv { get; set; }

    /// <summary>
    /// N=Nessuna sicurezza, S=SSL, T=TLS
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string em_securec { get; set; } = null!;

    /// <summary>
    /// Quali dati usare per connettersi al server di posta in uscita (A = Autenticata, stessi dati di quella in ingresso. N = Non autenticata, nome utente e pwd non necessari. L = Autenticata, con dati diversi rispetto alla connessione in ingresso.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? em_configu { get; set; }

    /// <summary>
    /// nome server di posta (solo organiz.. interna ditta) in uscita
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? em_nomeservu { get; set; }

    /// <summary>
    /// numero porta del  server di posta (solo organiz.. interna ditta) in uscita
    /// </summary>
    public int em_portaservu { get; set; }

    /// <summary>
    /// N=Nessuna sicurezza, S=SSL, T=TLS
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string em_securecu { get; set; } = null!;

    /// <summary>
    /// nome utente per colegamento posta a server exchange in uscita (se diverso da quello in entrata)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? em_exchuseru { get; set; }

    /// <summary>
    /// password per l&apos;account di posta (solo organiz.. interna ditta) relativo a og_exchuseru in uscita (se diverso da quello in entrata)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? em_pwdmailu { get; set; }

    /// <summary>
    /// Data e ora ultima ricezione e-mail
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? em_ultaggmail { get; set; }

    /// <summary>
    /// firma (html o plain text) per le mail in uscita
    /// </summary>
    [Unicode(false)]
    public string? em_firmamail { get; set; }
}
