using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "pa_riga", "pa_progr", "codditt")]
[Table("TTPRIANA")]
public partial class TTPRIANA
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public int pa_riga { get; set; }

    [Key]
    public int pa_progr { get; set; }

    public int pa_conto { get; set; }

    public short pa_codcena { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string pa_codcfam { get; set; } = null!;

    public int pa_commeca { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string pa_subcommeca { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string pa_unmis { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa_quant { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? pa_darave { get; set; }

    [Column(TypeName = "money")]
    public decimal pa_importo { get; set; }

    [Column(TypeName = "money")]
    public decimal pa_impval { get; set; }

    [Column(TypeName = "money")]
    public decimal pa_impolist { get; set; }

    [Column(TypeName = "money")]
    public decimal pa_importoda { get; set; }

    [Column(TypeName = "money")]
    public decimal pa_impvalda { get; set; }

    [Column(TypeName = "money")]
    public decimal pa_impolistda { get; set; }

    public int pa_controp { get; set; }

    public short pa_codvalu { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa_cambio { get; set; }

    [Unicode(false)]
    public string? pa_note { get; set; }

    public int pa_mastro { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? pa_datini { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? pa_datfin { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa_quantda { get; set; }

    /// <summary>
    /// Conto cont. gen.
    /// </summary>
    public int pa_contocg { get; set; }

    /// <summary>
    /// Liv. di ribaltamento (1=da centro com, 2 da centro aus., 3 da centro princ.)
    /// </summary>
    public short pa_livrib { get; set; }

    /// <summary>
    /// Cod. centro origine (da ribaltamento)
    /// </summary>
    public short pa_codcenaorig { get; set; }

    /// <summary>
    /// Cod. conto origine (da ribaltamento)
    /// </summary>
    public int pa_contoorig { get; set; }

    /// <summary>
    /// Tipo ore manod. (N=Normali, S=Straord, F=Fest, O=Notturni, G=nott./Festivi, H=ferie I=infortuni  M=malatt P=permessi X=extra-straord Y=str.fest  Q=nott.30 T=straord.25 U=straord.nott.50 V=straord nott.fest75)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pa_tipore { get; set; } = null!;

    /// <summary>
    /// descr. conto CA
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? pa_descr1 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? pa_descena { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? pa_descfam { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? pa_descomme { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? pa_descontrop { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? pa_desvalu { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? pa_descontocg { get; set; }

    /// <summary>
    /// des. cod. centro origine
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? pa_descenaor { get; set; }

    /// <summary>
    /// des conto orig.
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? pa_descontoor { get; set; }

    /// <summary>
    /// Id del task di commessa
    /// </summary>
    public int pa_pmtaskid { get; set; }

    /// <summary>
    /// Saldo task commessa C/S
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pa_pmsalcon { get; set; } = null!;

    /// <summary>
    /// Qta disimpegnata su commessa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa_pmqtadis { get; set; }

    /// <summary>
    /// Valore disimpegno su commessa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pa_pmvaldis { get; set; }

    /// <summary>
    /// Qta disimpegnata su commessa da
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa_pmqtadisda { get; set; }

    /// <summary>
    /// Valore disimpegno su commessa da
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pa_pmvaldisda { get; set; }

    /// <summary>
    /// Qta residua  su commessa prima di ..
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa_pmqtares { get; set; }

    /// <summary>
    /// Valore residuo su commessa prima di ..
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pa_pmvalres { get; set; }

    /// <summary>
    /// Qta residua  su commessadopo di ..
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa_pmqtarim { get; set; }

    /// <summary>
    /// Valore residuo su commessa dopo di ..
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pa_pmvalrim { get; set; }

    /// <summary>
    /// descr. task (unbound)
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? pa_destask { get; set; }

    /// <summary>
    /// Origine
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pa_origine { get; set; } = null!;

    /// <summary>
    /// Data registrazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pa_datreg { get; set; }

    /// <summary>
    /// Numero Registrazione
    /// </summary>
    public int pa_numreg { get; set; }

    /// <summary>
    /// flag se preventivi a livello di gruppo (S/N/F=figlio di prev di gr.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pa_prevgrup { get; set; } = null!;

    /// <summary>
    /// tipo gest costi : 1=solo pianif 2=solo costo 3=costo e qta 4=costo e lavoro 5=costo,qta e lavoro
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pa_gestcost { get; set; } = null!;
}
