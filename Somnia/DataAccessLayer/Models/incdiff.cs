using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "in_codincdiff")]
[Table("incdiff")]
[Index("in_num", "in_conto", "in_datscad", "in_datreg", "in_status", "codditt", Name = "incdiff_Keysec")]
public partial class incdiff
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// codice ABPD
    /// </summary>
    [Key]
    public int in_codincdiff { get; set; }

    /// <summary>
    /// tipo titolo di credito: A=Assegno, P=pagherò, T = tratta. per ora gestito solo &apos;A&apos;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string in_tipo { get; set; } = null!;

    /// <summary>
    /// titolo di credito ricevuto (E) o emesso (E)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string in_riem { get; set; } = null!;

    /// <summary>
    /// Data accettazione titolo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime in_datreg { get; set; }

    /// <summary>
    /// numero identificativo titolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string in_num { get; set; } = null!;

    /// <summary>
    /// Importo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal in_importo { get; set; }

    /// <summary>
    /// Codice conto cliente / fornitore
    /// </summary>
    public int in_conto { get; set; }

    /// <summary>
    /// Codice banca cg no partite+scadenze, facoltativo partite
    /// </summary>
    public int in_conbanca { get; set; }

    /// <summary>
    /// Cod. Abi assegno
    /// </summary>
    public int in_abi { get; set; }

    /// <summary>
    /// Cod. Cab assegno
    /// </summary>
    public int in_cab { get; set; }

    /// <summary>
    /// Num. conto corrente assegno
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? in_numcc { get; set; }

    /// <summary>
    /// Nome banca assegno
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? in_banc1 { get; set; }

    /// <summary>
    /// Nome filiale assegno
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? in_banc2 { get; set; }

    /// <summary>
    /// Data scadenza titolo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime in_datscad { get; set; }

    /// <summary>
    /// status assegno: 1=icevuto/emesso, 2=sostituito/annullato prima della scadenza, 3=scaduto, 4=presentato all&apos;incasso, 5=tornato insoluto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string in_status { get; set; } = null!;

    /// <summary>
    /// Causale cg all&apos;emissione/ricevimento (tabcauc)
    /// </summary>
    public short in_causric { get; set; }

    /// <summary>
    /// Causale cg alla maturazione (tabcauc)
    /// </summary>
    public short in_causmat { get; set; }

    /// <summary>
    /// Data registraz. contabile per status 1 e 3
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? in_datregcg { get; set; }

    /// <summary>
    /// Num. registraz. contabile per status 1 e 3
    /// </summary>
    public int in_numregcg { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? in_note { get; set; }
}
