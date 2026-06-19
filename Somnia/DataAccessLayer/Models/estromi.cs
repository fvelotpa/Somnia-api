using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Estromissioni crediti iva
/// </summary>
[PrimaryKey("codditt", "es_lipeanno", "es_lipemese", "es_lpmentri", "es_origestr")]
public partial class estromi
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short es_lipeanno { get; set; }

    /// <summary>
    /// Mese o trimetre (per i trimestrali 3=1.o trim, 6=2.o trim, 9=3.o trim 12=4.o trim)  13 = acc. iva dicembre 14=iva annuale
    /// </summary>
    [Key]
    public short es_lipemese { get; set; }

    /// <summary>
    /// Liquidazione Mensile/Trimestrale/Annuale
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string es_lpmentri { get; set; } = null!;

    /// <summary>
    /// Tipo. F=da F24 in Iva  I=da Iva in F24, T = cred.iva di attiv trim. utilizzato per attiv mens, M = come T ma al contrario, C= cred. da recup. per ecc di vers. da liquid. pr, D=debito da vers da liquid H=cred in cap K=cred.da c. V=da iva p.a iva co Y= X=A, N = cred.comp. da azienda acquisita/incorporata, O = cred. Iva dell&apos;anno da azienda acquisita/incorporata
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string es_origestr { get; set; } = null!;

    /// <summary>
    /// Importo estromissione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal es_importo { get; set; }

    /// <summary>
    /// record generato in automatico da programma di liq. iva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string es_autom { get; set; } = null!;

    /// <summary>
    /// note
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? es_note { get; set; }

    /// <summary>
    /// S = estromiss. riferita a capogruppo, N = riferita a liquidaizone normale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string es_capog { get; set; } = null!;
}
