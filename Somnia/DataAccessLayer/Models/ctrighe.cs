using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ctr_progr", "ctr_annoimp", "ctr_modulo")]
[Table("ctrighe")]
public partial class ctrighe
{
    /// <summary>
    /// ID progressivo dell&apos;elaborazione
    /// </summary>
    [Key]
    public int ctr_progr { get; set; }

    /// <summary>
    /// Mese
    /// </summary>
    public short ctr_mese { get; set; }

    /// <summary>
    /// Trimestre
    /// </summary>
    public short ctr_trimestre { get; set; }

    /// <summary>
    /// Eventi eccezionali
    /// </summary>
    public short ctr_eventiecc { get; set; }

    /// <summary>
    /// Totale operazioni attive
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ctr_totoperatt { get; set; }

    /// <summary>
    /// Totale operazioni passive
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ctr_totoperpass { get; set; }

    /// <summary>
    /// IVA esigibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ctr_ivaesig { get; set; }

    /// <summary>
    /// IVA detratta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ctr_ivadetr { get; set; }

    /// <summary>
    /// IVA dovuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ctr_ivadovuta { get; set; }

    /// <summary>
    /// IVA a credito
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ctr_ivacred { get; set; }

    /// <summary>
    /// Debito periodo precedente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ctr_debprec { get; set; }

    /// <summary>
    /// Credito periodo precedente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ctr_credprec { get; set; }

    /// <summary>
    /// Credito anno precedente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ctr_credannoprec { get; set; }

    /// <summary>
    /// Versamenti auto UE
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ctr_versautoue { get; set; }

    /// <summary>
    /// Crediti d&apos;imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ctr_credimposta { get; set; }

    /// <summary>
    /// Interessi dovuti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ctr_interdov { get; set; }

    /// <summary>
    /// Acconto dovuto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ctr_accdov { get; set; }

    /// <summary>
    /// Importo IVA da versare
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ctr_impvers { get; set; }

    /// <summary>
    /// Importo IVA a credito
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ctr_impcred { get; set; }

    /// <summary>
    /// Anno imposta
    /// </summary>
    [Key]
    public short ctr_annoimp { get; set; }

    /// <summary>
    /// Numero modulo
    /// </summary>
    [Key]
    public short ctr_modulo { get; set; }

    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Subfornitura (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ctr_subforn { get; set; } = null!;

    /// <summary>
    /// Operazioni straordinarie S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ctr_opstraor { get; set; } = null!;

    /// <summary>
    /// Metodo acconto
    /// </summary>
    public short ctr_metodo { get; set; }
}
