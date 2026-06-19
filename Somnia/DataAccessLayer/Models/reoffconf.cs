using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Configurazione del retail in modalità disconnessa
/// </summary>
[PrimaryKey("rc_codstab", "codditt")]
[Table("reoffconf")]
[Index("rc_ultagg", Name = "reoffconf_rc_ultagg")]
[Index("rc_dtorsyncneg", Name = "reoffconf_tm_datdoc")]
[Index("rc_dtorsend", Name = "reoffconf_tm_datdoc1")]
[Index("rc_dtorsendok", Name = "reoffconf_tm_datdoc2")]
[Index("rc_dtorsyncsrv", Name = "reoffconf_tm_datdoc3")]
[Index("rc_dtorrec", Name = "reoffconf_tm_datdoc4")]
[Index("rc_dtorrecok", Name = "reoffconf_tm_datdoc5")]
public partial class reoffconf
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice stabilimento (negozio)
    /// </summary>
    [Key]
    public int rc_codstab { get; set; }

    /// <summary>
    /// Tipo di modalità offline (disconnessa o recovery)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_tipo { get; set; } = null!;

    /// <summary>
    /// Indirizzo IP o nome del server
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? rc_indserv { get; set; }

    /// <summary>
    /// Cartella del server dove salvare o cercare i file di sincronizzazione
    /// </summary>
    [StringLength(255)]
    public string rc_cartella { get; set; } = null!;

    /// <summary>
    /// Porta per connessioni socket con il server
    /// </summary>
    public short rc_porta { get; set; }

    /// <summary>
    /// Prefisso del nome file usato per la sincronizzazione
    /// </summary>
    [StringLength(50)]
    public string rc_nomefile { get; set; } = null!;

    /// <summary>
    /// Data\ora ultima sincronizzazione dei dati del negozio sul server completata correttamente
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rc_dtorsyncneg { get; set; }

    /// <summary>
    /// Data\ora invio dei dati inviati dal negozio al server
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rc_dtorsend { get; set; }

    /// <summary>
    /// Data\ora invio dei dati inviati dal negozio al server andata a buon fine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rc_dtorsendok { get; set; }

    /// <summary>
    /// Data\ora ultima sincronizzazione dei dati del server sul negozio completata correttamente
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rc_dtorsyncsrv { get; set; }

    /// <summary>
    /// Data\ora invio dei dati inviati dal server al negozio
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rc_dtorrec { get; set; }

    /// <summary>
    /// Data\ora invio dei dati inviati dal server al negozio andata a buon fine
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rc_dtorrecok { get; set; }

    /// <summary>
    /// Invia tutti i dati dal negozio al server (senza filtri)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_sendall { get; set; } = null!;

    /// <summary>
    /// Invia tutti i dati dal server al negozio (senza filtri)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_recall { get; set; } = null!;

    /// <summary>
    /// Pacchetto 01 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg01 { get; set; } = null!;

    /// <summary>
    /// Pacchetto 02 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg02 { get; set; } = null!;

    /// <summary>
    /// Pacchetto 03 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg03 { get; set; } = null!;

    /// <summary>
    /// Pacchetto 04 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg04 { get; set; } = null!;

    /// <summary>
    /// Pacchetto 05 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg05 { get; set; } = null!;

    /// <summary>
    /// Pacchetto 06 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg06 { get; set; } = null!;

    /// <summary>
    /// Pacchetto 07 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg07 { get; set; } = null!;

    /// <summary>
    /// Pacchetto 08 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg08 { get; set; } = null!;

    /// <summary>
    /// Pacchetto 09 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg09 { get; set; } = null!;

    /// <summary>
    /// Pacchetto 10 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg10 { get; set; } = null!;

    /// <summary>
    /// Pacchetto 11 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg11 { get; set; } = null!;

    /// <summary>
    /// Pacchetto 12 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg12 { get; set; } = null!;

    /// <summary>
    /// Pacchetto 13 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg13 { get; set; } = null!;

    /// <summary>
    /// Pacchetto 14 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg14 { get; set; } = null!;

    /// <summary>
    /// Pacchetto 15 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg15 { get; set; } = null!;

    /// <summary>
    /// Pacchetto 16 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg16 { get; set; } = null!;

    /// <summary>
    /// Pacchetto 17 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg17 { get; set; } = null!;

    /// <summary>
    /// Pacchetto 18 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg18 { get; set; } = null!;

    /// <summary>
    /// Pacchetto 19 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg19 { get; set; } = null!;

    /// <summary>
    /// Pacchetto 20 dei dati inviati dal server al negozio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rc_pkg20 { get; set; } = null!;

    /// <summary>
    /// Ora primo invio da parte del negozio al server (modalità batch)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rc_orasend1 { get; set; }

    /// <summary>
    /// Ora secondo invio da parte del negozio al server (modalità batch)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rc_orasend2 { get; set; }

    /// <summary>
    /// Giorni della settimana in cui fare l&apos;invio (modalità batch)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string rc_ggsend { get; set; } = null!;

    /// <summary>
    /// Ora primo invio da parte del server al negozio (modalità batch)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rc_orarec1 { get; set; }

    /// <summary>
    /// Ora secondo invio da parte del server al negozio (modalità batch)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rc_orarec2 { get; set; }

    /// <summary>
    /// Giorni della settimana in cui fare la ricezione (modalità batch)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string rc_ggrec { get; set; } = null!;

    /// <summary>
    /// Data ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rc_ultagg { get; set; }

    /// <summary>
    /// Abilita trasferimento dati tramite FTP
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string rc_ftp { get; set; } = null!;

    /// <summary>
    /// Indirizzo/Nome Server FTP dove collegarsi per caricare e scaricare i file
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? rc_serverftp { get; set; }

    /// <summary>
    /// Cartella FTP dove caricare\scaricare i file
    /// </summary>
    [StringLength(50)]
    public string? rc_cartellaftp { get; set; }

    /// <summary>
    /// Nome utente per l&apos;accesso all&apos;area FTP
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? rc_utenteftp { get; set; }

    /// <summary>
    /// Password per accesso all&apos;area FTP
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? rc_passwordftp { get; set; }

    /// <summary>
    /// Progressivo sincronizzazione database azienda
    /// </summary>
    public long rc_changetrackingid { get; set; }

    /// <summary>
    /// Progressivo sincronizzazione database arcproc
    /// </summary>
    public long rc_changetrackingidprc { get; set; }
}
