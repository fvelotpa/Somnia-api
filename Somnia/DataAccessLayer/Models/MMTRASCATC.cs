using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe documenti di carico/scarico magazzino dettaglio taglie
/// </summary>
[PrimaryKey("instid", "mm_tipork", "mm_anno", "mm_serie", "mm_numdoc", "mm_riga")]
[Table("MMTRASCATC")]
public partial class MMTRASCATC
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Tipo Documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string mm_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short mm_anno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mm_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int mm_numdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    [Key]
    public int mm_riga { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant01 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant02 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant03 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant04 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant05 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant06 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant07 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant08 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant09 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant10 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant11 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant12 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant13 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant14 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant15 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant16 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant17 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant18 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant19 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant20 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant21 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant22 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant23 { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale articolo)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant24 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis01 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis02 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis03 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis04 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis05 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis06 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis07 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis08 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis09 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis10 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis11 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis12 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis13 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis14 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis15 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis16 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis17 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis18 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis19 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis20 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis21 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis22 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis23 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_qtadis24 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis01 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis02 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis03 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis04 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis05 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis06 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis07 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis08 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis09 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis10 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis11 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis12 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis13 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis14 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis15 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis16 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis17 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis18 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis19 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis20 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis21 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis22 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis23 { get; set; }

    /// <summary>
    /// Quantita&apos; disimpegno np
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_npqtadis24 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae01 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae02 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae03 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae04 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae05 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae06 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae07 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae08 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae09 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae10 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae11 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae12 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae13 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae14 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae15 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae16 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae17 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae18 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae19 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae20 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae21 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae22 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae23 { get; set; }

    /// <summary>
    /// quantità evasa np. (solo prb)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_nprquae24 { get; set; }
}
