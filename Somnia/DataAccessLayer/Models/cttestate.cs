using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ctt_progr", "ctt_annoimp")]
[Table("cttestate")]
public partial class cttestate
{
    /// <summary>
    /// ID progressivo dell&apos;elaborazione
    /// </summary>
    [Key]
    public int ctt_progr { get; set; }

    /// <summary>
    /// Anno imposta
    /// </summary>
    [Key]
    public short ctt_annoimp { get; set; }

    /// <summary>
    /// Ultimo mese
    /// </summary>
    public short ctt_ultmese { get; set; }

    /// <summary>
    /// Codice carica
    /// </summary>
    public short ctt_codcarica { get; set; }

    /// <summary>
    /// Impegno alla presentazione
    /// </summary>
    public short ctt_imppres { get; set; }

    /// <summary>
    /// Data impegno
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ctt_dataimp { get; set; }

    /// <summary>
    /// Versione trasmessa (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ctt_prodef { get; set; } = null!;

    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string ctt_codfis { get; set; } = null!;

    /// <summary>
    /// Codice fiscale del dichiarante
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string ctt_codfisdich { get; set; } = null!;

    /// <summary>
    /// Codice fiscale dell&apos;intermediario
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string ctt_codfisinter { get; set; } = null!;

    /// <summary>
    /// Codice fiscale società
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string ctt_codfissoc { get; set; } = null!;

    /// <summary>
    /// Descrizione dell&apos;elaborazione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ctt_descr { get; set; } = null!;

    /// <summary>
    /// Firma dichiarazione (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ctt_firmadich { get; set; } = null!;

    /// <summary>
    /// Firma intermediario (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ctt_firmainter { get; set; } = null!;

    /// <summary>
    /// Flag conferma (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ctt_flconferma { get; set; } = null!;

    /// <summary>
    /// Identificativo software
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ctt_idsoftware { get; set; }

    /// <summary>
    /// Liquidazione di gruppo (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ctt_liqgruppo { get; set; } = null!;

    /// <summary>
    /// Nome file generato
    /// </summary>
    [StringLength(255)]
    public string? ctt_nomefile { get; set; }

    /// <summary>
    /// Partita IVA
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string ctt_pariva { get; set; } = null!;

    /// <summary>
    /// Partita IVA della controllante
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string ctt_parivacontroll { get; set; } = null!;

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? ctt_note { get; set; }

    /// <summary>
    /// Progressivo invio file comunicazioni IVA trimestrali
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string ctt_idinvio { get; set; } = null!;

    /// <summary>
    /// Paramentri di estrazione dati
    /// </summary>
    [Unicode(false)]
    public string? ctt_param { get; set; }
}
