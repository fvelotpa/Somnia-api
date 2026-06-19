using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "pr_tipork", "pr_anno", "pr_serie", "pr_numdoc")]
[Table("repratresi")]
public partial class repratresi
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string pr_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short pr_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string pr_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int pr_numdoc { get; set; }

    /// <summary>
    /// Progressivo univoco pratica
    /// </summary>
    public int pr_progr { get; set; }

    /// <summary>
    /// Data Pratica di reso
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pr_datpratica { get; set; }

    /// <summary>
    /// Cognome
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? pr_cognome { get; set; }

    /// <summary>
    /// Nome
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? pr_nome { get; set; }

    /// <summary>
    /// Rag.sociale
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? pr_ragsoc { get; set; }

    /// <summary>
    /// Indirizzo
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? pr_indir { get; set; }

    /// <summary>
    /// Cap
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? pr_cap { get; set; }

    /// <summary>
    /// Citta&apos;/localita&apos;
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? pr_citta { get; set; }

    /// <summary>
    /// Provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? pr_prov { get; set; }

    /// <summary>
    /// Cod.Fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? pr_codfis { get; set; }

    /// <summary>
    /// Partita Iva
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string? pr_pariva { get; set; }

    /// <summary>
    /// Num.telefono
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? pr_telef { get; set; }

    /// <summary>
    /// Num. fax
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? pr_fax { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? pr_email { get; set; }

    /// <summary>
    /// Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pr_imponibile { get; set; }

    /// <summary>
    /// Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pr_imposta { get; set; }

    /// <summary>
    /// Importo Totale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pr_totpratica { get; set; }

    /// <summary>
    /// Tipo pratica: 1=Restituzione contanti, 2=Generazione Buono, 3=Ricarica Tessera
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pr_tiporeso { get; set; } = null!;

    /// <summary>
    /// Codice Tessera Ricaricata (solo se tiporeso =  3)
    /// </summary>
    public int pr_codtes { get; set; }

    /// <summary>
    /// Data Scadenza Buono (solo se tiporeso =  2)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pr_datscad { get; set; }

    /// <summary>
    /// Registratore di cassa
    /// </summary>
    public int pr_codreec { get; set; }

    /// <summary>
    /// Matricola
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string pr_matricola { get; set; } = null!;

    /// <summary>
    /// Data corrispettivo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pr_datscovend { get; set; }

    /// <summary>
    /// Numero corrispettivo
    /// </summary>
    public int pr_numscovend { get; set; }

    /// <summary>
    /// Numero azzeramento registratore di cassa
    /// </summary>
    public int pr_numazz { get; set; }
}
