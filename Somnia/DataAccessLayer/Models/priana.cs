using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Movimenti di Contabilità analitica
/// </summary>
[PrimaryKey("pa_progr", "codditt")]
[Table("priana")]
public partial class priana
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Progressivo
    /// </summary>
    [Key]
    public int pa_progr { get; set; }

    /// <summary>
    /// Esercizio competenza
    /// </summary>
    public short pa_escomp { get; set; }

    /// <summary>
    /// Cod. conto
    /// </summary>
    public int pa_conto { get; set; }

    /// <summary>
    /// Cod. centro CA
    /// </summary>
    public short pa_codcena { get; set; }

    /// <summary>
    /// Cod. Linea
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string pa_codcfam { get; set; } = null!;

    /// <summary>
    /// Commessa
    /// </summary>
    public int pa_commeca { get; set; }

    /// <summary>
    /// Sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string pa_subcommeca { get; set; } = null!;

    /// <summary>
    /// Unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string pa_unmis { get; set; } = null!;

    /// <summary>
    /// Quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa_quant { get; set; }

    /// <summary>
    /// Dare/avere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? pa_darave { get; set; }

    /// <summary>
    /// Importo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pa_importo { get; set; }

    /// <summary>
    /// Importo in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pa_impval { get; set; }

    /// <summary>
    /// Importo da addebitare
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pa_impolist { get; set; }

    /// <summary>
    /// Importo DA
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pa_importoda { get; set; }

    /// <summary>
    /// Importo in valuta DA
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pa_impvalda { get; set; }

    /// <summary>
    /// Importo da Addebitare DA
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pa_impolistda { get; set; }

    /// <summary>
    /// Cod. Conto Contropartita
    /// </summary>
    public int pa_controp { get; set; }

    /// <summary>
    /// Cod. Valuta
    /// </summary>
    public short pa_codvalu { get; set; }

    /// <summary>
    /// Cambio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa_cambio { get; set; }

    /// <summary>
    /// Origine
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pa_origine { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? pa_mmtipork { get; set; }

    public short pa_mmanno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? pa_mmserie { get; set; }

    public int pa_mmnumdoc { get; set; }

    /// <summary>
    /// Data Documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pa_datdoc { get; set; }

    /// <summary>
    /// Numero Documento
    /// </summary>
    public int pa_numdoc { get; set; }

    /// <summary>
    /// Alfa documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string pa_alfdoc { get; set; } = null!;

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
    /// Riga registrazione PN
    /// </summary>
    public int pa_riga { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? pa_note { get; set; }

    /// <summary>
    /// Cod. Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string pa_codart { get; set; } = null!;

    /// <summary>
    /// Descrizione Articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? pa_desart { get; set; }

    /// <summary>
    /// Codice Operaio
    /// </summary>
    public short pa_codcope { get; set; }

    /// <summary>
    /// Cod. Lavorazione
    /// </summary>
    public short pa_codlavo { get; set; }

    /// <summary>
    /// Dalle ore
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa_daore { get; set; }

    /// <summary>
    /// Alle ore
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa_aore { get; set; }

    /// <summary>
    /// Numero lotto
    /// </summary>
    public int pa_lotto { get; set; }

    /// <summary>
    /// Mastro
    /// </summary>
    public int pa_mastro { get; set; }

    /// <summary>
    /// Data iniz competenza econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pa_datini { get; set; }

    /// <summary>
    /// Data fine competenza econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pa_datfin { get; set; }

    /// <summary>
    /// Registrazione Integrativa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pa_integr { get; set; } = null!;

    /// <summary>
    /// Quantità DA
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa_quantda { get; set; }

    /// <summary>
    /// Conto cont. gen. associato
    /// </summary>
    public int pa_contocg { get; set; }

    /// <summary>
    /// Liv. di ribaltamento (0=no rib 1=da centro com, 2 da centro aus., 3 da centro princ. a linee 4 a linee/art 5 a commessse 6 a linee/commesse  8=ratei/risc 9=libero storno)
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
    /// ID riga univoco progetto impiantisti
    /// </summary>
    public int pa_ivmid { get; set; }
}
