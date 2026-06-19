using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "sm_tipodist", "sm_anno", "sm_numdist", "sm_proriga")]
[Table("rsmriel")]
public partial class rsmriel
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo elenco
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string sm_tipodist { get; set; } = null!;

    /// <summary>
    /// Anno elenco
    /// </summary>
    [Key]
    public short sm_anno { get; set; }

    /// <summary>
    /// Numero distinta
    /// </summary>
    [Key]
    public short sm_numdist { get; set; }

    /// <summary>
    /// Riga nell&apos;elenco
    /// </summary>
    [Key]
    public short sm_proriga { get; set; }

    /// <summary>
    /// Numero elenco (id numerico di tabsmel)
    /// </summary>
    public short sm_numsmel { get; set; }

    /// <summary>
    /// Codice Cliente/fornitore
    /// </summary>
    public int sm_conto { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sm_alfdoc { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    public int sm_numdoc { get; set; }

    /// <summary>
    /// Data Documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime sm_datdoc { get; set; }

    /// <summary>
    /// imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sm_imponib { get; set; }

    /// <summary>
    /// Aliquota
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sm_aliq { get; set; }

    /// <summary>
    /// Tipo merce
    /// </summary>
    public short sm_tm { get; set; }

    /// <summary>
    /// Imposta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sm_imposta { get; set; }

    /// <summary>
    /// Totale fattura
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sm_totfat { get; set; }

    /// <summary>
    /// progressivo nr. fattura nell&apos;elenco
    /// </summary>
    public int sm_progfatt { get; set; }

    /// <summary>
    /// data reg. contab. preso da moviva
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? sm_datreg { get; set; }

    /// <summary>
    /// num. reg. contab. preso da moviva
    /// </summary>
    public int sm_numreg { get; set; }

    /// <summary>
    /// num. riga reg. contab. preso da moviva
    /// </summary>
    public int sm_rigareg { get; set; }

    /// <summary>
    /// Num. doc. ricevuto completo FE
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? sm_numdocex { get; set; }
}
