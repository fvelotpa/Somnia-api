using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Impostazioni retail disconnesso
/// </summary>
[Table("reoffline")]
[Index("ro_ultagg", Name = "reoffline_tc_datcom")]
public partial class reoffline
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo installazione disconnessa: &apos;N&apos; - Non disconnessa, &apos;S&apos; - Disconnessa Server, &apos;C&apos; - Disconnessa Client
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ro_tipoinst { get; set; } = null!;

    /// <summary>
    /// Cartella locale dove controllare i file da sincronizzare (solo se ro_tipoinst = &apos;S&apos;)
    /// </summary>
    [StringLength(255)]
    public string? ro_cartella { get; set; }

    /// <summary>
    /// Porta per connessioni socket tra server e negozio (solo se ro_tipoinst = &apos;S&apos;)
    /// </summary>
    public short ro_porta { get; set; }

    /// <summary>
    /// Codice negozio dell&apos;installazione attuale (solo se ro_tipoinst = &apos;C&apos;)
    /// </summary>
    public int ro_codstab { get; set; }

    /// <summary>
    /// Data ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ro_ultagg { get; set; }

    /// <summary>
    /// Ricerca i file su server FTP
    /// </summary>
    [StringLength(50)]
    public string ro_ftp { get; set; } = null!;

    /// <summary>
    /// Indirizzo/Nome Server FTP dove collegarsi per caricare e scaricare i file
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ro_serverftp { get; set; }

    /// <summary>
    /// Cartella FTP dove caricare\scaricare i file
    /// </summary>
    [StringLength(50)]
    public string? ro_cartellaftp { get; set; }

    /// <summary>
    /// Nome utente per l&apos;accesso all&apos;area FTP
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ro_utenteftp { get; set; }

    /// <summary>
    /// Password per accesso all&apos;area FTP
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ro_passwordftp { get; set; }

    /// <summary>
    /// Tipo sincronizzazione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ro_tiposync { get; set; } = null!;
}
